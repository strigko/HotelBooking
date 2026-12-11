using AutoMapper;
using HotelBooking.Application.DTOs.Auth;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Users;
using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtProvider _jwt;
    private readonly IOtpService _otp;
    private readonly INotificationService _notifications;
    private readonly IMapper _mapper;

    public AuthService(
        IUserRepository users,
        IPasswordHasher hasher,
        IJwtProvider jwt,
        IOtpService otp,
        INotificationService notifications,
        IMapper mapper)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwt;
        _otp = otp;
        _notifications = notifications;
        _mapper = mapper;
    }

    public async Task<MessageResponse> RegisterAsync(RegisterRequest request)
    {
        var email = NormalizeEmail(request.Email);
        if (await _users.EmailExistsAsync(email))
        {
            throw new ConflictException("User with this email already exists");
        }

        var user = _mapper.Map<User>(request);
        user.Email = email;
        user.PasswordHash = _hasher.Hash(request.Password);
        user.Role = UserRole.User;

        var code = _otp.Issue(user, OtpPurpose.EmailConfirmation);
        await _users.AddAsync(user);
        await _notifications.SendEmailConfirmationCodeAsync(user, code);

        return new MessageResponse("Registration successful. A confirmation code was sent to your email");
    }

    public async Task<MessageResponse> ConfirmEmailAsync(ConfirmEmailRequest request)
    {
        var user = await _users.GetByEmailAsync(NormalizeEmail(request.Email))
            ?? throw new BadRequestException("Invalid email or code");

        if (user.IsEmailConfirmed)
        {
            throw new BadRequestException("Email is already confirmed");
        }

        await _otp.VerifyAsync(user, request.Code, OtpPurpose.EmailConfirmation);
        user.IsEmailConfirmed = true;
        await _users.UpdateAsync(user);

        return new MessageResponse("Email confirmed. You can log in now");
    }

    public async Task<MessageResponse> ResendConfirmationAsync(EmailRequest request)
    {
        var user = await _users.GetByEmailAsync(NormalizeEmail(request.Email));
        if (user != null && !user.IsEmailConfirmed)
        {
            var code = _otp.Issue(user, OtpPurpose.EmailConfirmation);
            await _users.UpdateAsync(user);
            await _notifications.SendEmailConfirmationCodeAsync(user, code);
        }

        return new MessageResponse("If the account exists and is not confirmed, a new code was sent");
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(NormalizeEmail(request.Email));
        if (user == null || !_hasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password");
        }

        if (!user.IsEmailConfirmed)
        {
            throw new ForbiddenException("Email is not confirmed. Please confirm your email first");
        }

        var token = _jwt.GenerateToken(user);
        return new AuthResponse
        {
            Token = token.Token,
            ExpiresAt = token.ExpiresAt,
            User = _mapper.Map<UserDto>(user)
        };
    }

    public async Task<MessageResponse> ForgotPasswordAsync(EmailRequest request)
    {
        var user = await _users.GetByEmailAsync(NormalizeEmail(request.Email));
        if (user != null && user.IsEmailConfirmed)
        {
            var code = _otp.Issue(user, OtpPurpose.PasswordReset);
            await _users.UpdateAsync(user);
            await _notifications.SendPasswordResetCodeAsync(user, code);
        }

        return new MessageResponse("If the account exists, a password reset code was sent to the email");
    }

    public async Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _users.GetByEmailAsync(NormalizeEmail(request.Email))
            ?? throw new BadRequestException("Invalid email or code");

        await _otp.VerifyAsync(user, request.Code, OtpPurpose.PasswordReset);
        user.PasswordHash = _hasher.Hash(request.NewPassword);
        await _users.UpdateAsync(user);

        return new MessageResponse("Password was changed. You can log in with the new password");
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
