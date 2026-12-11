namespace HotelBooking.Domain.Entities;

public class Room
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Number { get; set; } = string.Empty;
    public int Floor { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid RoomTypeId { get; set; }
    public RoomType RoomType { get; set; } = null!;

    public List<Amenity> Amenities { get; set; } = new();
    public List<Booking> Bookings { get; set; } = new();
}
