using FluentValidation;
using TagerAI.Common.DTOs.Catalog;
using TagerAI.DAL.Data.Models.Catalog.Enums;

namespace TagerAI.BLL.Validators.Catalog;

public class ProductQueryParametersValidator : AbstractValidator<ProductQueryParameters>
{
    private static readonly string[] AllowedStatuses = [ProductStatuses.Active, ProductStatuses.Inactive, ProductStatuses.Draft];

    public ProductQueryParametersValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        //RuleFor(x => x.PageSize)
        //    .InclusiveBetween(1, 100);

        RuleFor(x => x.Status)
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Status must be one of the following values: active, inactive, draft.")
            .When(x => !string.IsNullOrEmpty(x.Status));
    }
}
