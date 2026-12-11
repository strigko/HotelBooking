using FluentValidation;
using HotelBooking.Application.DTOs.Rooms;

namespace HotelBooking.Application.Validators;

public class RoomRequestValidator : AbstractValidator<RoomRequest>
{
    public RoomRequestValidator()
    {
        RuleFor(x => x.Number).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Floor).InclusiveBetween(0, 100).WithMessage("Floor must be between 0 and 100");
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.RoomTypeId).NotEmpty().WithMessage("RoomTypeId is required");
        RuleFor(x => x.AmenityIds)
            .NotNull()
            .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
            .WithMessage("AmenityIds contains duplicates");
    }
}

public class RoomFilterValidator : PagedQueryValidator<RoomFilter>
{
    public RoomFilterValidator()
    {
        RuleFor(x => x.minPrice).GreaterThanOrEqualTo(0).When(x => x.minPrice.HasValue);
        RuleFor(x => x.maxPrice)
            .GreaterThanOrEqualTo(x => x.minPrice!.Value)
            .When(x => x.minPrice.HasValue && x.maxPrice.HasValue)
            .WithMessage("MaxPrice must not be less than MinPrice");
        RuleFor(x => x.guests).GreaterThan(0).When(x => x.guests.HasValue);
        RuleFor(x => x.sortBy).IsInEnum();

        RuleFor(x => x.availableTo)
            .NotNull().When(x => x.availableFrom.HasValue)
            .WithMessage("AvailableTo is required when AvailableFrom is set");
        RuleFor(x => x.availableFrom)
            .NotNull().When(x => x.availableTo.HasValue)
            .WithMessage("AvailableFrom is required when AvailableTo is set");
        RuleFor(x => x.availableTo)
            .GreaterThan(x => x.availableFrom!.Value)
            .When(x => x.availableFrom.HasValue && x.availableTo.HasValue)
            .WithMessage("AvailableTo must be later than AvailableFrom");
    }
}
