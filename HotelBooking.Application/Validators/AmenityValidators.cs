using FluentValidation;
using HotelBooking.Application.DTOs.Amenities;

namespace HotelBooking.Application.Validators;

public class AmenityRequestValidator : AbstractValidator<AmenityRequest>
{
    public AmenityRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public class AmenityFilterValidator : PagedQueryValidator<AmenityFilter>
{
}
