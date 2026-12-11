using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.RoomTypes;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces.Repositories;

public interface IRoomTypeRepository : IRepository<RoomType>
{
    Task<PagedResult<RoomType>> GetPagedAsync(RoomTypeFilter filter);
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null);
    Task<bool> HasRoomsAsync(Guid roomTypeId);
}
