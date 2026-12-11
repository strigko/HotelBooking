using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.DTOs.RoomTypes;

public class RoomTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
}

public class RoomTypeRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
}

public class RoomTypeFilter : PagedQuery
{
    public string? search { get; set; }
    public int? minCapacity { get; set; }
    public decimal? minPrice { get; set; }
    public decimal? maxPrice { get; set; }
}
