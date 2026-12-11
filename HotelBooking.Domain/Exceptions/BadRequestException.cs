namespace HotelBooking.Domain.Exceptions;

public class BadRequestException(string message) : Exception(message);
