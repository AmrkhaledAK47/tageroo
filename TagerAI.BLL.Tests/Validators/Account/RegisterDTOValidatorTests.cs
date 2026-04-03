using FluentValidation.TestHelper;
using TagerAI.BLL.DTOs.Account;
using TagerAI.BLL.Validators.Account;
using Xunit;

namespace TagerAI.BLL.Tests.Validators.Account;

public class RegisterDTOValidatorTests
{
    private readonly RegisterDTOValidator _validator = new();

    [Fact]
    public void Validate_ShouldPass_ForValidInput()
    {
        var dto = new RegisterDTO
        {
            Email = "owner@tenant.com",
            Password = "StrongPass1",
            ConfirmPassword = "StrongPass1",
            DisplayName = "Owner User",
            TenantName = "Tenant One"
        };

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ShouldFail_ForInvalidInput()
    {
        var dto = new RegisterDTO
        {
            Email = "bad-email",
            Password = "weak",
            ConfirmPassword = "different",
            DisplayName = string.Empty,
            TenantName = string.Empty
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Email);
        result.ShouldHaveValidationErrorFor(x => x.Password);
        result.ShouldHaveValidationErrorFor(x => x.ConfirmPassword);
        result.ShouldHaveValidationErrorFor(x => x.DisplayName);
        result.ShouldHaveValidationErrorFor(x => x.TenantName);
    }
}
