namespace TagerAI.DAL.Data.Models.Orders.Enums;

public static class OrderStates
{
    public const string Received = "received";
    public const string Confirmed = "confirmed";
    public const string Preparing = "preparing";
    public const string Ready = "ready";
    public const string Shipped = "shipped";
    public const string Cancelled = "cancelled";
}
