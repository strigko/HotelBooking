using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces.Infrastructure;

public record JwtTokenResult(string Token, DateTime ExpiresAt);

public interface IJwtProvider
{
    JwtTokenResult GenerateToken(User user);
}
