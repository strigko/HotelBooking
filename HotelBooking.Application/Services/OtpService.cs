using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Application.Services;

public class OtpService : IOtpService
{
    private const int LifetimeMinutes = 10;
    private const int MaxAttempts = 5;

    private readonly IOtpGenerator _generator;
    private readonly IUserRepository _users;

    public OtpService(IOtpGenerator generator, IUserRepository users)
    {
        _generator = generator;
        _users = users;
    }

    public string Issue(User user, OtpPurpose purpose)
    {
        var code = _generator.Generate();
        user.OtpCode = code;
        user.OtpType = purpose;
        user.OtpExpiresAt = DateTime.UtcNow.AddMinutes(LifetimeMinutes);
        user.OtpAttempts = 0;
        return code;
    }

    public async Task VerifyAsync(User user, string code, OtpPurpose purpose)
    {
        if (user.OtpCode == null || user.OtpType != purpose
            || user.OtpExpiresAt == null || user.OtpExpiresAt < DateTime.UtcNow)
        {
            throw new BadRequestException("Code is invalid or expired. Please request a new one");
        }

        if (user.OtpAttempts >= MaxAttempts)
        {
            throw new BadRequestException("Too many attempts. Please request a new code");
        }

        if (user.OtpCode != code)
        {
            user.OtpAttempts++;
            await _users.UpdateAsync(user);
            throw new BadRequestException("Invalid code");
        }

        user.OtpCode = null;
        user.OtpType = null;
        user.OtpExpiresAt = null;
        user.OtpAttempts = 0;
    }
}
