using FluentValidation;
using TagerAI.BLL.DTOs.Account.Auth;

namespace TagerAI.BLL.Validators.Account;

public class RefreshTokenDTOValidator : AbstractValidator<RefreshTokenDTO>
{
    public RefreshTokenDTOValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .MaximumLength(1024);
    }
}
