using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Users;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<PagedResult<User>> GetPagedAsync(UserFilter filter);
}
