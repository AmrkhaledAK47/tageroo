using FluentValidation;
using TagerAI.BLL.DTOs.Account.Auth;

namespace TagerAI.BLL.Validators.Account;

public class RegisterDTOValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterDTOValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress().MaximumLength(255);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(2).MaximumLength(255);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.") 
            .MaximumLength(20);

        RuleFor(x => x.StoreName)
            .NotEmpty().MaximumLength(255);

        RuleFor(x => x.Slug)
            .NotEmpty().MaximumLength(100)
            .Matches("^[a-z0-9-]+$").WithMessage("Slug must be lowercase letters, numbers, and hyphens only.");
    }
}

