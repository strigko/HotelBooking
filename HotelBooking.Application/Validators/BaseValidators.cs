using FluentValidation;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Validators;

public abstract class PagedQueryValidator<T> : AbstractValidator<T> where T : PagedQuery
{
    protected PagedQueryValidator()
    {
        RuleFor(x => x.page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be 1 or greater");
        RuleFor(x => x.pageSize)
            .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100");
    }
}

public static class RuleBuilderExtensions
{
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule)
        => rule
            .NotEmpty().WithMessage("Email is required")
            .MaximumLength(256).WithMessage("Email is too long")
            .EmailAddress().WithMessage("Email has invalid format");

    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule)
        => rule
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .MaximumLength(100).WithMessage("Password is too long")
            .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain a lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain a digit");

    public static IRuleBuilderOptions<T, string> OtpCode<T>(this IRuleBuilder<T, string> rule)
        => rule
            .NotEmpty().WithMessage("Code is required")
            .Matches("^[0-9]{6}$").WithMessage("Code must contain 6 digits");
}
