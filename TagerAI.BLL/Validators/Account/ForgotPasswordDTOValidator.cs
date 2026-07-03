using FluentValidation;
using TagerAI.BLL.DTOs.Account.Auth;

namespace TagerAI.BLL.Validators.Account;

public class ForgotPasswordDTOValidator : AbstractValidator<ForgotPasswordDTO>
{
    public ForgotPasswordDTOValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(255);
    }
}
