using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.CSVOrderRep
{
    public class CSVOrderRepo : ICSVOrderRepo
    {
        private readonly AppDbContext _context;

        public CSVOrderRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Order>> GetOrdersForExportAsync(
                 Guid ?tenantId,
                 string? status = null,
                 DateTimeOffset? dateFrom = null,
                 DateTimeOffset? dateTo = null,
                 Guid? customerId = null)
        {
            var query = _context.Orders
                .Where(o => o.TenantId == tenantId)
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .AsQueryable();

            

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.CurrentState == status);

            if (dateFrom.HasValue)
                query = query.Where(o => o.CreatedAt >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(o => o.CreatedAt <= dateTo.Value);

            if (customerId.HasValue)
                query = query.Where(o => o.CustomerId == customerId.Value);

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }
    }





}
