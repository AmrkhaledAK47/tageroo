using FluentValidation;
using TagerAI.BLL.DTOs.Channels;

namespace TagerAI.BLL.Validators.Channels;

public sealed class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    public SendMessageRequestValidator()
    {
        RuleFor(request => request.ClientMessageId).NotEmpty();
        RuleFor(request => request.Content).NotEmpty().MaximumLength(1000);
    }
}
