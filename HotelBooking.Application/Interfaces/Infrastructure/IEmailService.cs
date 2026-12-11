namespace HotelBooking.Application.Interfaces.Infrastructure;

public interface IEmailService
{
    Task<bool> SendAsync(string recipient, string subject, string htmlBody);
}
