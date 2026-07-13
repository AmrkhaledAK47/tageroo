using FluentValidation;
using TagerAI.BLL.DTOs.Catalog;

namespace TagerAI.BLL.Validators.Catalog;

public class CreateProductVariantDTOValidator : AbstractValidator<CreateProductVariantDto>
{
    public CreateProductVariantDTOValidator()
    {
        RuleFor(x => x.Color)
            .NotEmpty().WithMessage("Color is required.")
            .MaximumLength(100);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");
    }
}

public class CreateProductVariantSizeDTOValidator : AbstractValidator<CreateProductVariantSizeDto>
{
    public CreateProductVariantSizeDTOValidator()
    {
        RuleFor(x => x.SizeLabel)
            .NotEmpty().WithMessage("Size label is required.")
            .MaximumLength(50);

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative.");
    }
}
