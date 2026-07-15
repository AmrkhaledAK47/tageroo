using FluentValidation;
using TagerAI.BLL.DTOs.Catalog;

namespace TagerAI.BLL.Validators.Catalog;

public class SizeStockRequestValidator : AbstractValidator<SizeStockRequest>
{
    public SizeStockRequestValidator()
    {
        RuleFor(x => x.SizeLabel)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0);
    }
}
