using FluentValidation;
using HotelBooking.Application.DTOs.RoomTypes;

namespace HotelBooking.Application.Validators;

public class RoomTypeRequestValidator : AbstractValidator<RoomTypeRequest>
{
    public RoomTypeRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.PricePerNight).GreaterThan(0).WithMessage("Price must be greater than 0");
        RuleFor(x => x.Capacity).InclusiveBetween(1, 10).WithMessage("Capacity must be between 1 and 10");
    }
}

public class RoomTypeFilterValidator : PagedQueryValidator<RoomTypeFilter>
{
    public RoomTypeFilterValidator()
    {
        RuleFor(x => x.minCapacity).GreaterThan(0).When(x => x.minCapacity.HasValue);
        RuleFor(x => x.minPrice).GreaterThanOrEqualTo(0).When(x => x.minPrice.HasValue);
        RuleFor(x => x.maxPrice)
            .GreaterThanOrEqualTo(x => x.minPrice!.Value)
            .When(x => x.minPrice.HasValue && x.maxPrice.HasValue)
            .WithMessage("MaxPrice must not be less than MinPrice");
    }
}
