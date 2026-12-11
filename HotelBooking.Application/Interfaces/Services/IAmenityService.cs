using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Amenities;

namespace HotelBooking.Application.Interfaces.Services;

public interface IAmenityService
{
    Task<PagedResult<AmenityDto>> GetPagedAsync(AmenityFilter filter);
    Task<AmenityDto> GetByIdAsync(Guid id);
    Task<AmenityDto> CreateAsync(AmenityRequest request);
    Task<AmenityDto> UpdateAsync(Guid id, AmenityRequest request);
    Task DeleteAsync(Guid id);
}
