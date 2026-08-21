using FluentValidation.TestHelper;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Validators.Channels;

namespace TagerAI.BLL.Tests.Validators.Channels;

public sealed class SendMessageRequestValidatorTests
{
    private readonly SendMessageRequestValidator _validator = new();

    [Fact]
    public void Accepts_text_products_or_both()
    {
        _validator.TestValidate(new SendMessageRequest
        {
            ClientMessageId = Guid.NewGuid(),
            Content = "Hello"
        }).ShouldNotHaveAnyValidationErrors();
        _validator.TestValidate(new SendMessageRequest
        {
            ClientMessageId = Guid.NewGuid(),
            ProductIds = [Guid.NewGuid()]
        }).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Rejects_empty_duplicate_and_more_than_ten_products()
    {
        _validator.TestValidate(new SendMessageRequest { ClientMessageId = Guid.NewGuid() })
            .ShouldHaveValidationErrorFor(request => request);

        var duplicate = Guid.NewGuid();
        _validator.TestValidate(new SendMessageRequest
        {
            ClientMessageId = Guid.NewGuid(),
            ProductIds = [duplicate, duplicate]
        }).ShouldHaveValidationErrorFor(request => request.ProductIds);

        _validator.TestValidate(new SendMessageRequest
        {
            ClientMessageId = Guid.NewGuid(),
            ProductIds = Enumerable.Range(0, 11).Select(_ => Guid.NewGuid()).ToList()
        }).ShouldHaveValidationErrorFor(request => request.ProductIds);
    }
}
