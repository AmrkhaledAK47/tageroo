using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Search;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;
using Microsoft.EntityFrameworkCore;
namespace TagerAI.BLL.Services.Search
{
    public class SearchService : ISearchService
    {
        private readonly AppDbContext _context;

        public SearchService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<GeneralResult<SearchResultDto>> SearchAsync(Guid tenantId, string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
                return GeneralResult<SearchResultDto>.Ok(new SearchResultDto());

            var q = query.ToLower().Trim();
            var result = new SearchResultDto();

            // Customers — search by name, phone, email
            var customers = await _context.Customers
                .Where(c => c.TenantId == tenantId
                         && c.DeletedAt == null
                         && (
                             (c.Name != null && c.Name.ToLower().Contains(q)) ||
                             (c.Phone != null && c.Phone.Contains(q)) ||
                             (c.Email != null && c.Email.ToLower().Contains(q))
                         ))
                .Take(5)
                .Select(c => new SearchItemDto
                {
                    Id = c.Id.ToString(),
                    Title = c.Name ?? "Unknown",
                    Subtitle = c.Phone ?? c.Email,
                    Type = "customer",
                    Route = $"/customers/{c.Id}"
                })
                .ToListAsync();

            result.Customers = customers;

            // Orders — search by order number, customer name, city
            var orders = await _context.Orders
                .Where(o => o.TenantId == tenantId
                         && (
                             o.OrderNumber.ToLower().Contains(q) ||
                             (o.Customer.Name != null && o.Customer.Name.ToLower().Contains(q)) ||
                             (o.City != null && o.City.ToLower().Contains(q))
                         ))
                .Take(5)
                .Select(o => new SearchItemDto
                {
                    Id = o.Id.ToString(),
                    Title = $"#{o.OrderNumber}",
                    Subtitle = o.Customer.Name ?? "Unknown customer",
                    Badge = o.CurrentState,
                    Type = "order",
                    Route = $"/orders/{o.Id}"
                })
                .ToListAsync();

            result.Orders = orders;

            // Conversations — search by last message preview, customer name
            var conversations = await _context.Conversations
                .Where(c => c.TenantId == tenantId
                         && c.DeletedAt == null
                         && (
                             (c.CustomerName != null && c.CustomerName.ToLower().Contains(q)) ||
                             (c.LastMessagePreview != null && c.LastMessagePreview.ToLower().Contains(q)) ||
                             (c.CustomerChannelHandle != null && c.CustomerChannelHandle.ToLower().Contains(q))
                         ))
                .Take(5)
                .Select(c => new SearchItemDto
                {
                    Id = c.Id.ToString(),
                    Title = c.CustomerName ?? "Unknown",
                    Subtitle = c.LastMessagePreview,
                    Badge = c.Status,
                    Type = "conversation",
                    Route = $"/inbox/{c.Id}"
                })
                .ToListAsync();

            result.Conversations = conversations;

            // Products — search by name, description
            var products = await _context.Products
                .Where(p => p.TenantId == tenantId
                         && p.DeletedAt == null
                         && (
                             p.Name.ToLower().Contains(q) ||
                             (p.Description != null && p.Description.ToLower().Contains(q))
                         ))
                .Take(5)
                .Select(p => new SearchItemDto
                {
                    Id = p.Id.ToString(),
                    Title = p.Name,
                    Subtitle = $"EGP {p.BasePrice}",
                    Badge = p.Status,
                    Type = "product",
                    Route = $"/products/{p.Id}/edit"
                })
                .ToListAsync();

            result.Products = products;

            result.TotalCount = result.Customers.Count
                + result.Orders.Count
                + result.Conversations.Count
                + result.Products.Count;

            return GeneralResult<SearchResultDto>.Ok(result);
        }

    }
}
