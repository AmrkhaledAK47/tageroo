using FluentValidation;
using TagerAI.BLL.DTOs.Catalog;

namespace TagerAI.BLL.Validators.Catalog;

public class CreateProductDTOValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDTOValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(255);

        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Base price cannot be negative.");
    }
}
