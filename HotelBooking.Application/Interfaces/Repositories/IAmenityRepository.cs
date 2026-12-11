using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Amenities;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces.Repositories;

public interface IAmenityRepository : IRepository<Amenity>
{
    Task<PagedResult<Amenity>> GetPagedAsync(AmenityFilter filter);
    Task<List<Amenity>> GetByIdsAsync(IEnumerable<Guid> ids);
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null);
}
