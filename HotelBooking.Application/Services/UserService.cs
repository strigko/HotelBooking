using AutoMapper;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Users;
using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;

    public UserService(
        IUserRepository users,
        IPasswordHasher hasher,
        ICurrentUserService currentUser,
        IMapper mapper)
    {
        _users = users;
        _hasher = hasher;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<UserDto> GetCurrentAsync()
    {
        var user = await GetUserOrThrowAsync(_currentUser.UserId);
        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> UpdateProfileAsync(UpdateProfileRequest request)
    {
        var user = await GetUserOrThrowAsync(_currentUser.UserId);
        _mapper.Map(request, user);
        await _users.UpdateAsync(user);
        return _mapper.Map<UserDto>(user);
    }

    public async Task<MessageResponse> ChangePasswordAsync(ChangePasswordRequest request)
    {
        var user = await GetUserOrThrowAsync(_currentUser.UserId);
        if (!_hasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new BadRequestException("Current password is incorrect");
        }

        user.PasswordHash = _hasher.Hash(request.NewPassword);
        await _users.UpdateAsync(user);
        return new MessageResponse("Password changed");
    }

    public async Task<PagedResult<UserDto>> GetPagedAsync(UserFilter filter)
    {
        var users = await _users.GetPagedAsync(filter);
        return users.Map(u => _mapper.Map<UserDto>(u));
    }

    public async Task<UserDto> GetByIdAsync(Guid id)
    {
        var user = await GetUserOrThrowAsync(id);
        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> ChangeRoleAsync(Guid id, ChangeRoleRequest request)
    {
        if (id == _currentUser.UserId)
        {
            throw new BadRequestException("You cannot change your own role");
        }

        var user = await GetUserOrThrowAsync(id);
        user.Role = request.Role;
        await _users.UpdateAsync(user);
        return _mapper.Map<UserDto>(user);
    }

    private async Task<User> GetUserOrThrowAsync(Guid id)
        => await _users.GetByIdAsync(id) ?? throw new NotFoundException("User not found");
}
