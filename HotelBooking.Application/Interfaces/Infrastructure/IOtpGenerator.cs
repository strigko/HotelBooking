namespace HotelBooking.Application.Interfaces.Infrastructure;

public interface IOtpGenerator
{
    string Generate(int length = 6);
}
