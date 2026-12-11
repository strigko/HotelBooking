namespace HotelBooking.Domain.Entities;

public class Amenity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    public List<Room> Rooms { get; set; } = new();
}
