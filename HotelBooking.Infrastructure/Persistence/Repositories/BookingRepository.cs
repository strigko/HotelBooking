using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Bookings;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public class BookingRepository : Repository<Booking>, IBookingRepository
{
    public BookingRepository(AppDbContext db) : base(db) { }

    public async Task<PagedResult<Booking>> GetPagedAsync(BookingFilter filter)
    {
        var query = Db.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Room).ThenInclude(r => r.RoomType)
            .AsQueryable();

        if (filter.status.HasValue)
            query = query.Where(b => b.Status == filter.status.Value);
        if (filter.roomId.HasValue)
            query = query.Where(b => b.RoomId == filter.roomId.Value);
        if (filter.userId.HasValue)
            query = query.Where(b => b.UserId == filter.userId.Value);
        if (filter.checkInFrom.HasValue)
            query = query.Where(b => b.CheckInDate >= filter.checkInFrom.Value);
        if (filter.checkInTo.HasValue)
            query = query.Where(b => b.CheckInDate <= filter.checkInTo.Value);

        if (!string.IsNullOrWhiteSpace(filter.search))
        {
            var s = filter.search.Trim();
            query = query.Where(b => b.User.Email.Contains(s) || b.Room.Number.Contains(s));
        }

        query = filter.sortDesc
            ? query.OrderByDescending(b => b.CreatedAt)
            : query.OrderBy(b => b.CreatedAt);

        return await query.ToPagedResultAsync(filter.page, filter.pageSize);
    }

    public Task<Booking?> GetByIdWithDetailsAsync(Guid id)
        => Db.Bookings
            .Include(b => b.User)
            .Include(b => b.Room).ThenInclude(r => r.RoomType)
            .FirstOrDefaultAsync(b => b.Id == id);

    public Task<bool> HasOverlapAsync(Guid roomId, DateOnly checkIn, DateOnly checkOut)
        => Db.Bookings.AnyAsync(b =>
            b.RoomId == roomId
            && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed)
            && b.CheckInDate < checkOut
            && b.CheckOutDate > checkIn);
}
