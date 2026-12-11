using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces.Services;

public interface INotificationService
{
    Task SendEmailConfirmationCodeAsync(User user, string code);
    Task SendPasswordResetCodeAsync(User user, string code);
    Task SendBookingCreatedAsync(Booking booking);
    Task SendBookingStatusChangedAsync(Booking booking);
}
