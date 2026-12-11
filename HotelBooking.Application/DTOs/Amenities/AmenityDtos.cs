using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.DTOs.Amenities;

public class AmenityDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class AmenityRequest
{
    public string Name { get; set; } = string.Empty;
}

public class AmenityFilter : PagedQuery
{
    public string? search { get; set; }
}
