using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Rooms;

namespace HotelBooking.Application.Interfaces.Services;

public interface IRoomService
{
    Task<PagedResult<RoomDto>> GetPagedAsync(RoomFilter filter);
    Task<RoomDto> GetByIdAsync(Guid id);
    Task<RoomDto> CreateAsync(RoomRequest request);
    Task<RoomDto> UpdateAsync(Guid id, RoomRequest request);
    Task DeleteAsync(Guid id);
}
