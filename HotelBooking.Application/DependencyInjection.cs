using FluentValidation;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Application.Mapping;
using HotelBooking.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBooking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoomTypeService, RoomTypeService>();
        services.AddScoped<IAmenityService, AmenityService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
