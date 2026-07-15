using FluentValidation;
using TagerAI.BLL.DTOs.Catalog;

namespace TagerAI.BLL.Validators.Catalog;

public class VariantImageDtoValidator : AbstractValidator<VariantImageDto>
{
    public VariantImageDtoValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty();
    }
}

public class CreateVariantRequestValidator : AbstractValidator<CreateVariantRequest>
{
    public CreateVariantRequestValidator()
    {
        RuleFor(x => x.Color)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Sku)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.Sku));

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.LowStockThreshold)
            .GreaterThanOrEqualTo(0);

        RuleForEach(x => x.Images)
            .SetValidator(new VariantImageDtoValidator());

        RuleFor(x => x.SizeStocks)
            .NotEmpty()
            .WithMessage("A variant must have at least one size/stock entry");

        RuleForEach(x => x.SizeStocks)
            .SetValidator(new SizeStockRequestValidator());
    }
}

public class UpdateVariantRequestValidator : AbstractValidator<UpdateVariantRequest>
{
    public UpdateVariantRequestValidator()
    {
        RuleFor(x => x.Color)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Sku)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.Sku));

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.LowStockThreshold)
            .GreaterThanOrEqualTo(0);

        RuleForEach(x => x.Images)
            .SetValidator(new VariantImageDtoValidator());
    }
}

public class ChangeVariantStatusRequestValidator : AbstractValidator<ChangeVariantStatusRequest>
{
    private static readonly string[] AllowedStatuses = { "active", "inactive" };

    public ChangeVariantStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Status must be one of the following values: active, inactive.");
    }
}
