using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Bookings;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces.Repositories;

public interface IBookingRepository : IRepository<Booking>
{
    Task<PagedResult<Booking>> GetPagedAsync(BookingFilter filter);
    Task<Booking?> GetByIdWithDetailsAsync(Guid id);
    Task<bool> HasOverlapAsync(Guid roomId, DateOnly checkIn, DateOnly checkOut);
}
