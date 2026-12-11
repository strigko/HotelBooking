using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.RoomTypes;

namespace HotelBooking.Application.Interfaces.Services;

public interface IRoomTypeService
{
    Task<PagedResult<RoomTypeDto>> GetPagedAsync(RoomTypeFilter filter);
    Task<RoomTypeDto> GetByIdAsync(Guid id);
    Task<RoomTypeDto> CreateAsync(RoomTypeRequest request);
    Task<RoomTypeDto> UpdateAsync(Guid id, RoomTypeRequest request);
    Task DeleteAsync(Guid id);
}
