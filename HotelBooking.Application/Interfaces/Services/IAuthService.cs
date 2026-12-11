using HotelBooking.Application.DTOs.Auth;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Interfaces.Services;

public interface IAuthService
{
    Task<MessageResponse> RegisterAsync(RegisterRequest request);
    Task<MessageResponse> ConfirmEmailAsync(ConfirmEmailRequest request);
    Task<MessageResponse> ResendConfirmationAsync(EmailRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<MessageResponse> ForgotPasswordAsync(EmailRequest request);
    Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request);
}
