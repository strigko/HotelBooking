using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.RoomTypes;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public class RoomTypeRepository : Repository<RoomType>, IRoomTypeRepository
{
    public RoomTypeRepository(AppDbContext db) : base(db) { }

    public async Task<PagedResult<RoomType>> GetPagedAsync(RoomTypeFilter filter)
    {
        var query = Db.RoomTypes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.search))
        {
            var s = filter.search.Trim();
            query = query.Where(t => t.Name.Contains(s) || (t.Description != null && t.Description.Contains(s)));
        }
        if (filter.minCapacity.HasValue)
            query = query.Where(t => t.Capacity >= filter.minCapacity.Value);
        if (filter.minPrice.HasValue)
            query = query.Where(t => t.PricePerNight >= filter.minPrice.Value);
        if (filter.maxPrice.HasValue)
            query = query.Where(t => t.PricePerNight <= filter.maxPrice.Value);

        return await query
            .OrderBy(t => t.PricePerNight)
            .ToPagedResultAsync(filter.page, filter.pageSize);
    }

    public Task<bool> NameExistsAsync(string name, Guid? excludeId = null)
        => Db.RoomTypes.AnyAsync(t => t.Name == name && (excludeId == null || t.Id != excludeId));

    public Task<bool> HasRoomsAsync(Guid roomTypeId)
        => Db.Rooms.AnyAsync(r => r.RoomTypeId == roomTypeId);
}
