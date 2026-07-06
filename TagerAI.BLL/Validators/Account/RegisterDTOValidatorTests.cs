using FluentValidation.TestHelper;
using TagerAI.BLL.DTOs.Account.Auth;
using TagerAI.BLL.Validators.Account;
using Xunit;

namespace TagerAI.BLL.Tests.Validators.Account;

public class RegisterDTOValidatorTests
{
    private readonly RegisterDTOValidator _validator = new();

    [Fact]
    public void Validate_ShouldPass_ForValidInput()
    {
        var dto = new RegisterRequestDto
        {
            Name = "Owner User",
            Email = "owner@tenant.com",
            Password = "StrongPass1",
            Name = "Owner User",
            PhoneNumber = "+201001001000",
            StoreName = "Tenant One",
            Slug = "tenant-one"
        };

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ShouldFail_ForInvalidInput()
    {
        var dto = new RegisterRequestDto
        {
            Name = "A", // too short
            Email = "bad-email",
            Password = "weak",
            Name = string.Empty,
            PhoneNumber = string.Empty,
            StoreName = string.Empty,
            Slug = "Invalid Slug"
        };

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Name);
        result.ShouldHaveValidationErrorFor(x => x.Email);
        result.ShouldHaveValidationErrorFor(x => x.Password);
        result.ShouldHaveValidationErrorFor(x => x.Name);
        result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
        result.ShouldHaveValidationErrorFor(x => x.StoreName);
        result.ShouldHaveValidationErrorFor(x => x.Slug);
    }
}
