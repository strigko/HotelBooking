using FluentValidation;
using HotelBooking.Application.DTOs.Bookings;

namespace HotelBooking.Application.Validators;

public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    private const int MaxNights = 30;

    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.RoomId).NotEmpty().WithMessage("RoomId is required");

        RuleFor(x => x.CheckInDate)
            .Must(d => d >= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Check-in date cannot be in the past");

        RuleFor(x => x.CheckOutDate)
            .GreaterThan(x => x.CheckInDate)
            .WithMessage("Check-out date must be later than check-in date");

        RuleFor(x => x)
            .Must(x => x.CheckOutDate.DayNumber - x.CheckInDate.DayNumber <= MaxNights)
            .When(x => x.CheckOutDate > x.CheckInDate)
            .OverridePropertyName("Dates")
            .WithMessage($"Maximum stay is {MaxNights} nights");

        RuleFor(x => x.GuestsCount).InclusiveBetween(1, 10).WithMessage("Guests count must be between 1 and 10");
        RuleFor(x => x.Comment).MaximumLength(500);
    }
}

public class BookingFilterValidator : PagedQueryValidator<BookingFilter>
{
    public BookingFilterValidator()
    {
        RuleFor(x => x.status).IsInEnum().When(x => x.status.HasValue);
        RuleFor(x => x.checkInTo)
            .GreaterThanOrEqualTo(x => x.checkInFrom!.Value)
            .When(x => x.checkInFrom.HasValue && x.checkInTo.HasValue)
            .WithMessage("CheckInTo must not be earlier than CheckInFrom");
    }
}
