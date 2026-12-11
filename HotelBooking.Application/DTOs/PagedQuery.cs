namespace HotelBooking.Application.DTOs;

public class PagedQuery
{
    public int page { get; set; } = 1;
    public int pageSize { get; set; } = 10;
}
