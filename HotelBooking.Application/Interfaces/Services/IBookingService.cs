using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Bookings;

namespace HotelBooking.Application.Interfaces.Services;

public interface IBookingService
{
    Task<BookingDto> CreateAsync(CreateBookingRequest request);
    Task<PagedResult<BookingDto>> GetMyAsync(BookingFilter filter);
    Task<PagedResult<BookingDto>> GetAllAsync(BookingFilter filter);
    Task<BookingDto> GetByIdAsync(Guid id);
    Task<BookingDto> CancelAsync(Guid id);
    Task<BookingDto> ConfirmAsync(Guid id);
    Task<BookingDto> CompleteAsync(Guid id);
}
