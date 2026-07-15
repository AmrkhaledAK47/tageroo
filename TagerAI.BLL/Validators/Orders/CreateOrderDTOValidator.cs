using FluentValidation;
using TagerAI.BLL.DTOs.Orders;

namespace TagerAI.BLL.Validators.Orders;

public class CreateOrderItemDTOValidator : AbstractValidator<CreateOrderItemDto>
{
    public CreateOrderItemDTOValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Product name is required.");
        
        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Unit price cannot be negative.");
            
        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
    }
}

public class CreateOrderDTOValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDTOValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .MinimumLength(3).WithMessage("Customer name must be at least 3 characters.")
            .MaximumLength(100);

        RuleFor(x => x.CustomerPhone)
            .NotEmpty()
            .MinimumLength(5).WithMessage("Customer phone must be at least 5 characters.")
            .MaximumLength(20);

        RuleFor(x => x.ShippingAddress)
            .NotEmpty()
            .MinimumLength(5).WithMessage("Shipping address must be at least 5 characters.")
            .MaximumLength(500);

        RuleFor(x => x.City)
            .NotEmpty()
            .MinimumLength(2).WithMessage("City must be at least 2 characters.")
            .MaximumLength(50);

        RuleFor(x => x.SpecialInstructions)
            .MaximumLength(1000);

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one item is required in the order.");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateOrderItemDTOValidator());
    }
}
