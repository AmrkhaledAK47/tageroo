using System.Collections.Generic;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class OrderStatusHistorySeed
{
    public static readonly List<OrderStatusHistory> Data = OrderSeed.StatusHistoryData;
}
