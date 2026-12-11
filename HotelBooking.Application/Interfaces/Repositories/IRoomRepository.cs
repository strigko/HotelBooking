using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Rooms;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces.Repositories;

public interface IRoomRepository : IRepository<Room>
{
    Task<PagedResult<Room>> GetPagedAsync(RoomFilter filter, bool includeInactive);
    Task<Room?> GetByIdWithDetailsAsync(Guid id);
    Task<bool> NumberExistsAsync(string number, Guid? excludeId = null);
    Task<bool> HasBookingsAsync(Guid roomId);
}
