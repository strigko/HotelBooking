using System.Linq.Expressions;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Rooms;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public class RoomRepository : Repository<Room>, IRoomRepository
{
    public RoomRepository(AppDbContext db) : base(db) { }

    public async Task<PagedResult<Room>> GetPagedAsync(RoomFilter filter, bool includeInactive)
    {
        var query = Db.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Include(r => r.Amenities)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(r => r.IsActive);
        else if (filter.isActive.HasValue)
            query = query.Where(r => r.IsActive == filter.isActive.Value);

        if (!string.IsNullOrWhiteSpace(filter.search))
        {
            var s = filter.search.Trim();
            query = query.Where(r => r.Number.Contains(s)
                                     || (r.Description != null && r.Description.Contains(s))
                                     || r.RoomType.Name.Contains(s));
        }
        if (filter.roomTypeId.HasValue)
            query = query.Where(r => r.RoomTypeId == filter.roomTypeId.Value);
        if (filter.minPrice.HasValue)
            query = query.Where(r => r.RoomType.PricePerNight >= filter.minPrice.Value);
        if (filter.maxPrice.HasValue)
            query = query.Where(r => r.RoomType.PricePerNight <= filter.maxPrice.Value);
        if (filter.guests.HasValue)
            query = query.Where(r => r.RoomType.Capacity >= filter.guests.Value);
        if (filter.floor.HasValue)
            query = query.Where(r => r.Floor == filter.floor.Value);

        if (filter.amenityIds is { Count: > 0 })
        {
            foreach (var amenityId in filter.amenityIds.Distinct())
            {
                var id = amenityId;
                query = query.Where(r => r.Amenities.Any(a => a.Id == id));
            }
        }

        if (filter.availableFrom.HasValue && filter.availableTo.HasValue)
        {
            var from = filter.availableFrom.Value;
            var to = filter.availableTo.Value;
            query = query.Where(r => !r.Bookings.Any(b =>
                (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed)
                && b.CheckInDate < to && b.CheckOutDate > from));
        }

        Expression<Func<Room, object>> sortKey = filter.sortBy switch
        {
            RoomSortBy.Price => r => r.RoomType.PricePerNight,
            RoomSortBy.Floor => r => r.Floor,
            RoomSortBy.Capacity => r => r.RoomType.Capacity,
            _ => r => r.Number
        };

        query = filter.sortDesc ? query.OrderByDescending(sortKey) : query.OrderBy(sortKey);

        return await query.ToPagedResultAsync(filter.page, filter.pageSize);
    }

    public Task<Room?> GetByIdWithDetailsAsync(Guid id)
        => Db.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Amenities)
            .FirstOrDefaultAsync(r => r.Id == id);

    public Task<bool> NumberExistsAsync(string number, Guid? excludeId = null)
        => Db.Rooms.AnyAsync(r => r.Number == number && (excludeId == null || r.Id != excludeId));

    public Task<bool> HasBookingsAsync(Guid roomId)
        => Db.Bookings.AnyAsync(b => b.RoomId == roomId);
}
