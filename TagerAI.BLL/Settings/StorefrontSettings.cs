namespace TagerAI.BLL.Settings;

public sealed class StorefrontSettings
{
    public const string SectionName = "Storefront";

    public string BaseUrl { get; init; } = "http://localhost:4200";
    public string CurrencyCode { get; init; } = "EGP";
    public string ProductButtonTitle { get; init; } = "View product";
}
