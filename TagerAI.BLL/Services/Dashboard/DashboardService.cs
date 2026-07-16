using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Dashboard;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;

namespace TagerAI.BLL.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<GeneralResult<DashboardSummaryDto>> GetSummaryAsync(Guid tenantId)
        {
            var stats = await GetStatsInternalAsync(tenantId);
            var recentOrders = await GetRecentOrdersAsync(tenantId);
            var alerts = await GetAlertsInternalAsync(tenantId);
            var charts = await GetChartsInternalAsync(tenantId);

            return GeneralResult<DashboardSummaryDto>.Ok(new DashboardSummaryDto
            {
                Stats = stats,
                RecentOrders = recentOrders,
                Alerts = alerts,
                Charts = charts
            });
        }

        public async Task<GeneralResult<AlertSnapshotDto>> GetAlertsAsync(Guid tenantId)
        {
            var alerts = await GetAlertsInternalAsync(tenantId);
            return GeneralResult<AlertSnapshotDto>.Ok(alerts);
        }

        public async Task<GeneralResult<ChartDataDto>> GetChartsAsync(Guid tenantId)
        {
            var charts = await GetChartsInternalAsync(tenantId);
            return GeneralResult<ChartDataDto>.Ok(charts);
        }

        // ── Private helpers ───────────────────────────────────────────────────────

        private async Task<DashboardStatsDto> GetStatsInternalAsync(Guid tenantId)
        {
            var now = DateTimeOffset.UtcNow;
            // FIX: build UTC-offset DateTimeOffset directly instead of `.Date`,
            // which returns a plain DateTime and gets reinterpreted using the
            // local machine timezone (+03:00) when compared against a
            // DateTimeOffset column — Npgsql only accepts offset 0.
            var todayStart = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero);
            var yesterdayStart = todayStart.AddDays(-1);
            var thirtyDaysAgo = now.AddDays(-30);

            // Orders today vs yesterday
            var ordersToday = await _context.Orders
                .CountAsync(o => o.TenantId == tenantId
                              && o.CreatedAt >= todayStart
                              && o.CurrentState != "cancelled");

            var ordersYesterday = await _context.Orders
                .CountAsync(o => o.TenantId == tenantId
                              && o.CreatedAt >= yesterdayStart
                              && o.CreatedAt < todayStart
                              && o.CurrentState != "cancelled");

            // Revenue today vs yesterday
            var revenueToday = await _context.Orders
                .Where(o => o.TenantId == tenantId
                         && o.CreatedAt >= todayStart
                         && o.CurrentState != "cancelled")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            var revenueYesterday = await _context.Orders
                .Where(o => o.TenantId == tenantId
                         && o.CreatedAt >= yesterdayStart
                         && o.CreatedAt < todayStart
                         && o.CurrentState != "cancelled")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            // Unread messages — conversations with unread count > 0
            var unreadMessages = await _context.Conversations
                .Where(c => c.TenantId == tenantId
                         && c.DeletedAt == null
                         && c.UnreadCount > 0)
                .SumAsync(c => (int?)c.UnreadCount) ?? 0;

            // Follow-up needed — open conversations not replied to in 24h
            var followUpCutoff = now.AddHours(-24);
            var followUpCount = await _context.Conversations
                .CountAsync(c => c.TenantId == tenantId
                              && c.DeletedAt == null
                              && c.Status == "open"
                              && c.LastMessageAt <= followUpCutoff);

            // Active customers in last 30 days
            var activeCustomers = await _context.Customers
                .CountAsync(c => c.TenantId == tenantId
                              && c.DeletedAt == null
                              && c.LastActiveAt >= thirtyDaysAgo);

            // Returning customers — more than 1 order
            var returningCustomers = await _context.Customers
                .CountAsync(c => c.TenantId == tenantId
                              && c.DeletedAt == null
                              && c.TotalOrders > 1);

            return new DashboardStatsDto
            {
                OrdersToday = ordersToday,
                OrdersYesterday = ordersYesterday,
                RevenueToday = revenueToday,
                RevenueYesterday = revenueYesterday,
                UnreadMessages = unreadMessages,
                MessagesNeedingFollowUp = followUpCount,
                ActiveCustomers = activeCustomers,
                ReturningCustomers = returningCustomers
            };
        }

        private async Task<List<OrderSummaryDto>> GetRecentOrdersAsync(Guid tenantId)
        {
            return await _context.Orders
                .Where(o => o.TenantId == tenantId)
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.Name ?? "Unknown",
                    CurrentState = o.CurrentState,
                    TotalAmount = o.TotalAmount,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();
        }

        private async Task<AlertSnapshotDto> GetAlertsInternalAsync(Guid tenantId)
        {
            var now = DateTimeOffset.UtcNow;
            var alerts = new List<AlertDto>();

            // Alert 1 — Conversations with no reply in 24h
            var followUpCutoff = now.AddHours(-24);
            var chatsWaiting = await _context.Conversations
                .CountAsync(c => c.TenantId == tenantId
                              && c.DeletedAt == null
                              && c.Status == "open"
                              && c.LastMessageAt <= followUpCutoff);

            if (chatsWaiting > 0)
            {
                alerts.Add(new AlertDto
                {
                    Type = "chats_waiting",
                    Message = $"{chatsWaiting} chat{(chatsWaiting > 1 ? "s" : "")} waiting for reply",
                    Severity = chatsWaiting > 5 ? "high" : "medium",
                    Count = chatsWaiting
                });
            }

            // Alert 2 — Orders missing phone number
            var ordersMissingPhone = await _context.Orders
                .CountAsync(o => o.TenantId == tenantId
                              && (o.Phone == null || o.Phone == string.Empty)
                              && o.CurrentState != "cancelled"
                              && o.CurrentState != "shipped");

            if (ordersMissingPhone > 0)
            {
                alerts.Add(new AlertDto
                {
                    Type = "orders_missing_phone",
                    Message = $"{ordersMissingPhone} order{(ordersMissingPhone > 1 ? "s" : "")} missing phone number",
                    Severity = "medium",
                    Count = ordersMissingPhone
                });
            }

            // Alert 3 — Low stock items
            var lowStockCount = await _context.ProductVariantSizeStocks
                .CountAsync(s => s.TenantId == tenantId
                              && s.StockQuantity <= s.ProductVariant.LowStockThreshold
                              && s.StockQuantity > 0
                              && s.ProductVariant.DeletedAt == null
                              && s.ProductVariant.Status == "active");

            if (lowStockCount > 0)
            {
                alerts.Add(new AlertDto
                {
                    Type = "low_stock",
                    Message = $"{lowStockCount} product variant{(lowStockCount > 1 ? "s" : "")} running low on stock",
                    Severity = "medium",
                    Count = lowStockCount
                });
            }

            // Alert 4 — Out of stock items
            var outOfStockCount = await _context.ProductVariantSizeStocks
                .CountAsync(s => s.TenantId == tenantId
                              && s.StockQuantity == 0
                              && s.ProductVariant.DeletedAt == null
                              && s.ProductVariant.Status == "active");

            if (outOfStockCount > 0)
            {
                alerts.Add(new AlertDto
                {
                    Type = "out_of_stock",
                    Message = $"{outOfStockCount} product variant{(outOfStockCount > 1 ? "s" : "")} out of stock",
                    Severity = "high",
                    Count = outOfStockCount
                });
            }

            // Alert 5 — Orders stuck in received for more than 2 hours
            var stuckCutoff = now.AddHours(-2);
            var stuckOrders = await _context.Orders
                .CountAsync(o => o.TenantId == tenantId
                              && o.CurrentState == "received"
                              && o.CreatedAt <= stuckCutoff);

            if (stuckOrders > 0)
            {
                alerts.Add(new AlertDto
                {
                    Type = "orders_stuck",
                    Message = $"{stuckOrders} order{(stuckOrders > 1 ? "s" : "")} not confirmed yet",
                    Severity = stuckOrders > 3 ? "high" : "medium",
                    Count = stuckOrders
                });
            }

            // Alert 6 — At-risk customers (inactive 30+ days with previous orders)
            var atRiskCutoff = now.AddDays(-30);
            var atRiskCount = await _context.Customers
                .CountAsync(c => c.TenantId == tenantId
                              && c.DeletedAt == null
                              && c.TotalOrders > 0
                              && c.LastActiveAt <= atRiskCutoff);

            if (atRiskCount > 0)
            {
                alerts.Add(new AlertDto
                {
                    Type = "at_risk_customers",
                    Message = $"{atRiskCount} customer{(atRiskCount > 1 ? "s" : "")} inactive for 30+ days",
                    Severity = "low",
                    Count = atRiskCount
                });
            }

            var snapshot = new AlertSnapshotDto
            {
                Alerts = alerts.OrderByDescending(a => a.Severity == "high" ? 2
                    : a.Severity == "medium" ? 1 : 0).ToList(),
                GeneratedAt = now,
                TotalCount = alerts.Sum(a => a.Count),
                HighCount = alerts.Count(a => a.Severity == "high"),
                MediumCount = alerts.Count(a => a.Severity == "medium")
            };

            return snapshot;
        }

        private async Task<ChartDataDto> GetChartsInternalAsync(Guid tenantId)
        {
            var now = DateTimeOffset.UtcNow;

            // Revenue last 7 days
            // FIX: same .Date issue as above
            var sevenDaysAgo = new DateTimeOffset(now.AddDays(-7).UtcDateTime.Date, TimeSpan.Zero);
            var revenueData = await _context.Orders
                .Where(o => o.TenantId == tenantId
                         && o.CreatedAt >= sevenDaysAgo
                         && o.CurrentState != "cancelled")
                .GroupBy(o => o.CreatedAt.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Revenue = g.Sum(o => o.TotalAmount),
                    Count = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            // Fill missing days with zeros
            var revenueLast7 = new List<RevenueChartPointDto>();
            for (int i = 6; i >= 0; i--)
            {
                var date = now.AddDays(-i).UtcDateTime.Date; // FIX: compare against UTC date consistently
                var point = revenueData.FirstOrDefault(x => x.Date == date);
                revenueLast7.Add(new RevenueChartPointDto
                {
                    Date = date.ToString("MMM dd"),
                    Revenue = point?.Revenue ?? 0,
                    OrderCount = point?.Count ?? 0
                });
            }

            // Order status breakdown
            var statusBreakdown = await _context.Orders
                .Where(o => o.TenantId == tenantId)
                .GroupBy(o => o.CurrentState)
                .Select(g => new OrderStatusBreakdownDto
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            // Top 5 products by units sold (last 30 days)
            var thirtyDaysAgo = now.AddDays(-30);
            var topProducts = await _context.OrderItems
                .Where(i => i.TenantId == tenantId
                         && i.Order.CreatedAt >= thirtyDaysAgo
                         && i.Order.CurrentState != "cancelled")
                .GroupBy(i => i.ProductName)
                .Select(g => new TopProductDto
                {
                    ProductName = g.Key,
                    TotalSold = g.Sum(i => i.Quantity),
                    TotalRevenue = g.Sum(i => i.Subtotal)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(5)
                .ToListAsync();

            return new ChartDataDto
            {
                RevenueLast7Days = revenueLast7,
                OrderStatusBreakdown = statusBreakdown,
                TopProducts = topProducts
            };
        }
    }
}