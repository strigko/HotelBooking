using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Interfaces.Services;

public interface IOtpService
{
    string Issue(User user, OtpPurpose purpose);
    Task VerifyAsync(User user, string code, OtpPurpose purpose);
}
