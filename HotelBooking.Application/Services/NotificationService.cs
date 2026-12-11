using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace HotelBooking.Application.Services;

public class NotificationService : INotificationService
{
    private readonly IEmailService _email;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IEmailService email, ILogger<NotificationService> logger)
    {
        _email = email;
        _logger = logger;
    }

    public Task SendEmailConfirmationCodeAsync(User user, string code)
        => SendAsync(user.Email, "Email confirmation",
            $"<h3>Hello, {user.FirstName}!</h3><p>Your email confirmation code: <b>{code}</b></p><p>The code is valid for 10 minutes.</p>");

    public Task SendPasswordResetCodeAsync(User user, string code)
        => SendAsync(user.Email, "Password reset",
            $"<h3>Hello, {user.FirstName}!</h3><p>Your password reset code: <b>{code}</b></p><p>If it was not you, just ignore this email.</p>");

    public Task SendBookingCreatedAsync(Booking booking)
        => SendAsync(booking.User.Email, "Booking created",
            $"<h3>Your booking is created</h3>{BookingInfo(booking)}<p>Status: <b>{booking.Status}</b>. Please wait for confirmation.</p>");

    public Task SendBookingStatusChangedAsync(Booking booking)
        => SendAsync(booking.User.Email, $"Booking {booking.Status}",
            $"<h3>Booking status changed</h3>{BookingInfo(booking)}<p>New status: <b>{booking.Status}</b></p>");

    private static string BookingInfo(Booking b)
        => $"<p>Room: <b>{b.Room.Number}</b> ({b.Room.RoomType.Name})<br/>" +
           $"Check-in: {b.CheckInDate:yyyy-MM-dd}<br/>Check-out: {b.CheckOutDate:yyyy-MM-dd}<br/>" +
           $"Guests: {b.GuestsCount}<br/>Total price: {b.TotalPrice:0.00}</p>";

    private async Task SendAsync(string recipient, string subject, string body)
    {
        var sent = await _email.SendAsync(recipient, subject, body);
        if (!sent)
        {
            _logger.LogWarning("Email '{Subject}' to {Recipient} was not sent", subject, recipient);
        }
    }
}
