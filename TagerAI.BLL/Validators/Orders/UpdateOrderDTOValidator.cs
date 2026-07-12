using FluentValidation;
using TagerAI.BLL.DTOs.Orders;

namespace TagerAI.BLL.Validators.Orders;

public class UpdateOrderDTOValidator : AbstractValidator<UpdateOrderDto>
{
    public UpdateOrderDTOValidator()
    {
        RuleFor(x => x.CustomerName)
            .MinimumLength(3).When(x => !string.IsNullOrEmpty(x.CustomerName))
            .MaximumLength(100);

        RuleFor(x => x.CustomerPhone)
            .MinimumLength(5).When(x => !string.IsNullOrEmpty(x.CustomerPhone))
            .MaximumLength(20);

        RuleFor(x => x.ShippingAddress)
            .MinimumLength(5).When(x => !string.IsNullOrEmpty(x.ShippingAddress))
            .MaximumLength(500);

        RuleFor(x => x.City)
            .MinimumLength(2).When(x => !string.IsNullOrEmpty(x.City))
            .MaximumLength(50);

        RuleFor(x => x.SpecialInstructions)
            .MaximumLength(1000);

        RuleFor(x => x.Items!)
            .NotEmpty().WithMessage("At least one item is required if updating items.")
            .When(x => x.Items != null);

        RuleForEach(x => x.Items!)
            .SetValidator(new CreateOrderItemDTOValidator())
            .When(x => x.Items != null);
    }
}
