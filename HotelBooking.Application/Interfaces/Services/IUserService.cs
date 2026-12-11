using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Users;

namespace HotelBooking.Application.Interfaces.Services;

public interface IUserService
{
    Task<UserDto> GetCurrentAsync();
    Task<UserDto> UpdateProfileAsync(UpdateProfileRequest request);
    Task<MessageResponse> ChangePasswordAsync(ChangePasswordRequest request);

    Task<PagedResult<UserDto>> GetPagedAsync(UserFilter filter);
    Task<UserDto> GetByIdAsync(Guid id);
    Task<UserDto> ChangeRoleAsync(Guid id, ChangeRoleRequest request);
}
