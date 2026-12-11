using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBooking.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        await db.Database.EnsureCreatedAsync();

        await SeedAdminAsync(db, hasher, configuration);
        await SeedHotelDataAsync(db);
    }

    private static async Task SeedAdminAsync(AppDbContext db, IPasswordHasher hasher, IConfiguration configuration)
    {
        var email = (configuration["Seed:AdminEmail"] ?? "admin@hotel.local").Trim().ToLowerInvariant();
        var password = configuration["Seed:AdminPassword"] ?? "Admin123!";

        if (await db.Users.AnyAsync(u => u.Email == email))
        {
            return;
        }

        db.Users.Add(new User
        {
            Email = email,
            PasswordHash = hasher.Hash(password),
            FirstName = "Hotel",
            LastName = "Admin",
            Role = UserRole.Admin,
            IsEmailConfirmed = true
        });
        await db.SaveChangesAsync();
    }

    private static async Task SeedHotelDataAsync(AppDbContext db)
    {
        if (await db.RoomTypes.AnyAsync())
        {
            return;
        }

        var standard = new RoomType { Name = "Standard", Description = "Cozy room for one or two guests", PricePerNight = 50, Capacity = 2 };
        var deluxe = new RoomType { Name = "Deluxe", Description = "Spacious room with a city view", PricePerNight = 90, Capacity = 3 };
        var family = new RoomType { Name = "Family", Description = "Two bedrooms for a family", PricePerNight = 130, Capacity = 4 };
        var suite = new RoomType { Name = "Suite", Description = "Luxury suite with a living room", PricePerNight = 220, Capacity = 4 };

        var wifi = new Amenity { Name = "Wi-Fi" };
        var ac = new Amenity { Name = "Air conditioning" };
        var tv = new Amenity { Name = "TV" };
        var minibar = new Amenity { Name = "Mini bar" };
        var balcony = new Amenity { Name = "Balcony" };
        var seaView = new Amenity { Name = "Sea view" };
        var breakfast = new Amenity { Name = "Breakfast included" };

        var rooms = new List<Room>
        {
            new() { Number = "101", Floor = 1, RoomType = standard, Amenities = { wifi, tv } },
            new() { Number = "102", Floor = 1, RoomType = standard, Amenities = { wifi, tv, ac } },
            new() { Number = "103", Floor = 1, RoomType = standard, Amenities = { wifi } },
            new() { Number = "201", Floor = 2, RoomType = deluxe, Amenities = { wifi, tv, ac, balcony } },
            new() { Number = "202", Floor = 2, RoomType = deluxe, Amenities = { wifi, tv, ac, minibar, seaView } },
            new() { Number = "203", Floor = 2, RoomType = deluxe, Amenities = { wifi, tv, ac, balcony, seaView } },
            new() { Number = "301", Floor = 3, RoomType = family, Amenities = { wifi, tv, ac, breakfast } },
            new() { Number = "302", Floor = 3, RoomType = family, Amenities = { wifi, tv, ac, balcony, breakfast } },
            new() { Number = "401", Floor = 4, RoomType = suite, Amenities = { wifi, tv, ac, minibar, balcony, seaView, breakfast } },
            new() { Number = "402", Floor = 4, RoomType = suite, Description = "Closed for renovation", IsActive = false, Amenities = { wifi, tv, ac } }
        };

        db.Rooms.AddRange(rooms);
        await db.SaveChangesAsync();
    }
}
