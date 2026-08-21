using FluentValidation;
using TagerAI.BLL.DTOs.Channels;

namespace TagerAI.BLL.Validators.Channels;

public sealed class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    public SendMessageRequestValidator()
    {
        RuleFor(request => request.ClientMessageId).NotEmpty();
        RuleFor(request => request.Content).MaximumLength(1000);
        RuleFor(request => request.ProductIds)
            .Must(ids => ids.Count <= 10)
            .WithMessage("A message can contain at most 10 products.");
        RuleFor(request => request.ProductIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Product selections must be unique.");
        RuleFor(request => request)
            .Must(request => !string.IsNullOrWhiteSpace(request.Content) || request.ProductIds.Count > 0)
            .WithMessage("A message must contain text or at least one product.");
    }
}
