using System.Security.Cryptography;
using HotelBooking.Application.Interfaces.Infrastructure;

namespace HotelBooking.Infrastructure.Security;

public class OtpGenerator : IOtpGenerator
{
    public string Generate(int length = 6)
    {
        var chars = new char[length];
        for (var i = 0; i < length; i++)
        {
            chars[i] = (char)('0' + RandomNumberGenerator.GetInt32(0, 10));
        }
        return new string(chars);
    }
}
