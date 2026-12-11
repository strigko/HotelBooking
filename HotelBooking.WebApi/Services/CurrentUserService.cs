using System.Security.Claims;
using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.Domain.Enums;

namespace HotelBooking.WebApi.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid UserId => Guid.TryParse(Principal?.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;

    public bool IsAdmin => Principal?.FindFirst("role")?.Value == nameof(UserRole.Admin);
}
