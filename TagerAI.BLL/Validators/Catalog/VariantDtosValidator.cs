using FluentValidation;
using TagerAI.BLL.DTOs.Catalog;

namespace TagerAI.BLL.Validators.Catalog;

public class VariantImageDtoValidator : AbstractValidator<VariantImageDto>
{
    public VariantImageDtoValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty()
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithErrorCode("VariantImage.Url.InvalidFormat")
            .WithMessage("Image URL must be a valid absolute URI (e.g. https://cdn.example.com/image.jpg).");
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

        // At most one image may be flagged as primary.
        RuleFor(x => x.Images)
            .Must(images => images.Count(image => image.IsPrimary) <= 1)
            .WithMessage("At most one image may be marked as primary.");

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

        // At most one image may be flagged as primary.
        RuleFor(x => x.Images)
            .Must(images => images.Count(image => image.IsPrimary) <= 1)
            .WithMessage("At most one image may be marked as primary.");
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
