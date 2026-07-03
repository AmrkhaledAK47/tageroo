using FluentValidation;
using TagerAI.BLL.DTOs.Account.Auth;

namespace TagerAI.BLL.Validators.Account;

public class LoginDTOValidator : AbstractValidator<LoginRequestDto>
{
    public LoginDTOValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(255);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(256);
    }
}
