namespace HotelBooking.Application.Interfaces.Infrastructure;

public interface ICurrentUserService
{
    Guid UserId { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
}
