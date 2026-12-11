using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Amenities;

namespace HotelBooking.Application.DTOs.Rooms;

public class RoomDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public int Floor { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public Guid RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
    public List<AmenityDto> Amenities { get; set; } = new();
}

public class RoomRequest
{
    public string Number { get; set; } = string.Empty;
    public int Floor { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid RoomTypeId { get; set; }
    public List<Guid> AmenityIds { get; set; } = new();
}

public enum RoomSortBy
{
    Number = 0,
    Price = 1,
    Floor = 2,
    Capacity = 3
}

public class RoomFilter : PagedQuery
{
    public string? search { get; set; }
    public Guid? roomTypeId { get; set; }
    public decimal? minPrice { get; set; }
    public decimal? maxPrice { get; set; }
    public int? guests { get; set; }
    public int? floor { get; set; }
    public List<Guid>? amenityIds { get; set; }
    public DateOnly? availableFrom { get; set; }
    public DateOnly? availableTo { get; set; }
    public bool? isActive { get; set; }
    public RoomSortBy sortBy { get; set; } = RoomSortBy.Number;
    public bool sortDesc { get; set; }
}
