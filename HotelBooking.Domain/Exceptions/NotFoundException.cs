namespace HotelBooking.Domain.Exceptions;

public class NotFoundException(string message) : Exception(message);
