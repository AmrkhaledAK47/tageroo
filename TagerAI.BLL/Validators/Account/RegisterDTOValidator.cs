using FluentValidation;
using TagerAI.BLL.DTOs.Account;

namespace TagerAI.BLL.Validators.Account;

public class RegisterDTOValidator : AbstractValidator<RegisterDTO>
{
    public RegisterDTOValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(255);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .Equal(x => x.Password);

        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.TenantName)
            .NotEmpty()
            .MaximumLength(255);
    }
}
