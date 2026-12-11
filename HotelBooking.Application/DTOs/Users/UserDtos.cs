using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.DTOs.Users;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; }
    public bool IsEmailConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateProfileRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class ChangeRoleRequest
{
    public UserRole Role { get; set; }
}

public class UserFilter : PagedQuery
{
    public string? search { get; set; }
    public UserRole? role { get; set; }
    public bool? isEmailConfirmed { get; set; }
    public DateTime? createdFrom { get; set; }
    public DateTime? createdTo { get; set; }
}
