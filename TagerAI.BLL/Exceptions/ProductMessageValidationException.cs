namespace TagerAI.BLL.Exceptions;

public sealed class ProductMessageValidationException : Exception
{
    public ProductMessageValidationException(string code, string message) : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}
