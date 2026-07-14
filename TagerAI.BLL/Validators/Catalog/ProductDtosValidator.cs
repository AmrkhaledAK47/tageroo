using FluentValidation;
using TagerAI.BLL.DTOs.Catalog;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.BLL.Validators.Catalog;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    private static readonly string[] AllowedStatuses = [ProductStatuses.Active, ProductStatuses.Inactive, ProductStatuses.Draft];

    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Status)
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Status must be one of the following values: active, inactive, draft.");

        RuleFor(x => x.Variants)
            .NotEmpty()
            .WithMessage("A product must have at least one variant");

        RuleForEach(x => x.Variants)
            .SetValidator(new CreateVariantRequestValidator());
    }
}

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    private static readonly string[] AllowedStatuses = [ProductStatuses.Active, ProductStatuses.Inactive, ProductStatuses.Draft];

    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Status)
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Status must be one of the following values: active, inactive, draft.");
    }
}
