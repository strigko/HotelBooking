using FluentValidation;
using HotelBooking.Application.DTOs.Users;

namespace HotelBooking.Application.Validators;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Phone number must contain 10-15 digits")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
    }
}

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Current password is required");
        RuleFor(x => x.NewPassword).StrongPassword();
        RuleFor(x => x.NewPassword)
            .NotEqual(x => x.CurrentPassword).WithMessage("New password must differ from the current one");
    }
}

public class ChangeRoleRequestValidator : AbstractValidator<ChangeRoleRequest>
{
    public ChangeRoleRequestValidator()
    {
        RuleFor(x => x.Role).IsInEnum().WithMessage("Unknown role");
    }
}

public class UserFilterValidator : PagedQueryValidator<UserFilter>
{
    public UserFilterValidator()
    {
        RuleFor(x => x.role).IsInEnum().When(x => x.role.HasValue);
        RuleFor(x => x.createdTo)
            .GreaterThanOrEqualTo(x => x.createdFrom!.Value)
            .When(x => x.createdFrom.HasValue && x.createdTo.HasValue)
            .WithMessage("CreatedTo must not be earlier than CreatedFrom");
    }
}
