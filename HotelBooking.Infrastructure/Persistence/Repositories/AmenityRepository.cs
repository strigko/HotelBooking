using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Amenities;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public class AmenityRepository : Repository<Amenity>, IAmenityRepository
{
    public AmenityRepository(AppDbContext db) : base(db) { }

    public async Task<PagedResult<Amenity>> GetPagedAsync(AmenityFilter filter)
    {
        var query = Db.Amenities.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.search))
        {
            var s = filter.search.Trim();
            query = query.Where(a => a.Name.Contains(s));
        }

        return await query
            .OrderBy(a => a.Name)
            .ToPagedResultAsync(filter.page, filter.pageSize);
    }

    public Task<List<Amenity>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var idList = ids.ToList();
        return Db.Amenities.Where(a => idList.Contains(a.Id)).ToListAsync();
    }

    public Task<bool> NameExistsAsync(string name, Guid? excludeId = null)
        => Db.Amenities.AnyAsync(a => a.Name == name && (excludeId == null || a.Id != excludeId));
}
