using AutoMapper;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Bookings;
using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookings;
    private readonly IRoomRepository _rooms;
    private readonly INotificationService _notifications;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;

    public BookingService(
        IBookingRepository bookings,
        IRoomRepository rooms,
        INotificationService notifications,
        ICurrentUserService currentUser,
        IMapper mapper)
    {
        _bookings = bookings;
        _rooms = rooms;
        _notifications = notifications;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<BookingDto> CreateAsync(CreateBookingRequest request)
    {
        var room = await _rooms.GetByIdWithDetailsAsync(request.RoomId)
            ?? throw new NotFoundException("Room not found");

        if (!room.IsActive)
        {
            throw new BadRequestException("This room is not available for booking");
        }

        if (request.GuestsCount > room.RoomType.Capacity)
        {
            throw new BadRequestException($"Room capacity is {room.RoomType.Capacity} guest(s)");
        }

        if (await _bookings.HasOverlapAsync(room.Id, request.CheckInDate, request.CheckOutDate))
        {
            throw new ConflictException("Room is already booked for the selected dates");
        }

        var nights = request.CheckOutDate.DayNumber - request.CheckInDate.DayNumber;

        var booking = _mapper.Map<Booking>(request);
        booking.UserId = _currentUser.UserId;
        booking.PricePerNight = room.RoomType.PricePerNight;
        booking.TotalPrice = room.RoomType.PricePerNight * nights;
        booking.Status = BookingStatus.Pending;

        await _bookings.AddAsync(booking);

        var created = await GetBookingOrThrowAsync(booking.Id);
        await _notifications.SendBookingCreatedAsync(created);
        return _mapper.Map<BookingDto>(created);
    }

    public async Task<PagedResult<BookingDto>> GetMyAsync(BookingFilter filter)
    {
        filter.userId = _currentUser.UserId;
        var result = await _bookings.GetPagedAsync(filter);
        return result.Map(b => _mapper.Map<BookingDto>(b));
    }

    public async Task<PagedResult<BookingDto>> GetAllAsync(BookingFilter filter)
    {
        var result = await _bookings.GetPagedAsync(filter);
        return result.Map(b => _mapper.Map<BookingDto>(b));
    }

    public async Task<BookingDto> GetByIdAsync(Guid id)
    {
        var booking = await GetBookingOrThrowAsync(id);
        EnsureCanAccess(booking);
        return _mapper.Map<BookingDto>(booking);
    }

    public async Task<BookingDto> CancelAsync(Guid id)
    {
        var booking = await GetBookingOrThrowAsync(id);
        EnsureCanAccess(booking);

        if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.Confirmed)
        {
            throw new BadRequestException("Only pending or confirmed bookings can be cancelled");
        }

        if (!_currentUser.IsAdmin && booking.CheckInDate <= Today())
        {
            throw new BadRequestException("Booking cannot be cancelled after the check-in date has come");
        }

        return await ChangeStatusAsync(booking, BookingStatus.Cancelled);
    }

    public async Task<BookingDto> ConfirmAsync(Guid id)
    {
        var booking = await GetBookingOrThrowAsync(id);
        if (booking.Status != BookingStatus.Pending)
        {
            throw new BadRequestException("Only pending bookings can be confirmed");
        }

        return await ChangeStatusAsync(booking, BookingStatus.Confirmed);
    }

    public async Task<BookingDto> CompleteAsync(Guid id)
    {
        var booking = await GetBookingOrThrowAsync(id);
        if (booking.Status != BookingStatus.Confirmed)
        {
            throw new BadRequestException("Only confirmed bookings can be completed");
        }

        if (booking.CheckInDate > Today())
        {
            throw new BadRequestException("Booking cannot be completed before the check-in date");
        }

        return await ChangeStatusAsync(booking, BookingStatus.Completed);
    }

    private async Task<BookingDto> ChangeStatusAsync(Booking booking, BookingStatus status)
    {
        booking.Status = status;
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookings.UpdateAsync(booking);
        await _notifications.SendBookingStatusChangedAsync(booking);
        return _mapper.Map<BookingDto>(booking);
    }

    private async Task<Booking> GetBookingOrThrowAsync(Guid id)
        => await _bookings.GetByIdWithDetailsAsync(id) ?? throw new NotFoundException("Booking not found");

    private void EnsureCanAccess(Booking booking)
    {
        if (!_currentUser.IsAdmin && booking.UserId != _currentUser.UserId)
        {
            throw new ForbiddenException("You do not have access to this booking");
        }
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
