using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.CSVOrderRep
{
    public interface ICSVOrderRepo
    {
        Task<List<Order>> GetOrdersForExportAsync(
                 Guid? tenantId,
                 string? status = null,
                 DateTimeOffset? dateFrom = null,
                 DateTimeOffset? dateTo = null,
                 Guid? customerId = null);
    }
}
