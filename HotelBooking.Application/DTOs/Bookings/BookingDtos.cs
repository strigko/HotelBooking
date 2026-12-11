using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.DTOs.Bookings;

public class BookingDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public Guid RoomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int Nights { get; set; }
    public int GuestsCount { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBookingRequest
{
    public Guid RoomId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int GuestsCount { get; set; } = 1;
    public string? Comment { get; set; }
}

public class BookingFilter : PagedQuery
{
    public BookingStatus? status { get; set; }
    public Guid? roomId { get; set; }
    public Guid? userId { get; set; }
    public DateOnly? checkInFrom { get; set; }
    public DateOnly? checkInTo { get; set; }
    public string? search { get; set; }
    public bool sortDesc { get; set; } = true;
}
