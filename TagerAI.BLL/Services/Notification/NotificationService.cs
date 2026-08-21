using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.DTOs.Notification;
using TagerAI.BLL.Jobs;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;


namespace TagerAI.BLL.Services.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;
        private readonly INotificationBroadcaster _broadcaster;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(AppDbContext context, INotificationBroadcaster broadcaster, ILogger<NotificationService> logger)
        {
            _context = context;
            _broadcaster = broadcaster;
            _logger = logger;
        }

        public async Task<GeneralResult<NotificationListDto>> GetNotificationsAsync(
            Guid tenantId, Guid userId)
        {
            var thirtyDaysAgo = DateTimeOffset.UtcNow.AddDays(-30);


            var notifications = await _context.Notifications
                .Where(n => n.TenantId == tenantId
                         && n.UserId == userId
                         && n.CreatedAt >= thirtyDaysAgo)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Type = n.Type,
                    Title = n.Title,
                    Message = n.Message,
                    EntityType = n.EntityType,
                    EntityId = n.EntityId,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            var unreadCount = notifications.Count(n => !n.IsRead);

            return GeneralResult<NotificationListDto>.Ok(new NotificationListDto
            {
                Items = notifications,
                UnreadCount = unreadCount,
                TotalCount = notifications.Count
            });
        }

        public async Task<GeneralResult<bool>> MarkAsReadAsync(
            Guid tenantId, Guid userId, Guid notificationId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId
                                       && n.TenantId == tenantId
                                       && n.UserId == userId);

            if (notification == null)
                return GeneralResult<bool>.Fail(
                    Errors.NotFound("Notification not found", "NotFound"));

            notification.IsRead = true;
            await _context.SaveChangesAsync();
            return GeneralResult<bool>.Ok(true);
        }

        public async Task<GeneralResult<bool>> MarkAllAsReadAsync(Guid tenantId, Guid userId)
        {
            // No need to load rows into memory just to flip a bool — do it in one round trip.
            await _context.Notifications
                .Where(n => n.TenantId == tenantId && n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

            return GeneralResult<bool>.Ok(true);
        }

        public async Task<GeneralResult<bool>> DismissAsync(
            Guid tenantId, Guid userId, Guid notificationId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId
                                       && n.TenantId == tenantId
                                       && n.UserId == userId);

            if (notification == null)
                return GeneralResult<bool>.Fail(
                    Errors.NotFound("Notification not found", "NotFound"));

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return GeneralResult<bool>.Ok(true);
        }

        // ── Central insert + push. Event-driven code calls this directly. ──
        public async Task NotifyAsync(Guid tenantId, Guid userId, string type, string title,
             string message, string? entityType = null, Guid? entityId = null)
        {
            _logger.LogInformation("Creating notification {Type} for user {User}", type, userId);
            var now = DateTimeOffset.UtcNow;

            var today = DateOnly.FromDateTime(now.UtcDateTime);
            var alreadyNotifiedToday = await _context.Notifications.AnyAsync(n =>
                n.TenantId == tenantId &&
                n.UserId == userId &&
                n.Type == type &&
                n.EntityId == entityId &&
                EF.Property<DateOnly>(n, "NotificationDay") == today);

            if (alreadyNotifiedToday)
            {
                _logger.LogDebug(
                    "Skipping {Type} for user {User} — already notified today (entity {EntityId})",
                    type, userId, entityId);
                return;
            }

            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                EntityType = entityType,
                EntityId = entityId,
                IsRead = false,
                CreatedAt = now,

            };

            _context.Notifications.Add(notification);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsDedupViolation(ex))
            {
                _context.Entry(notification).State = EntityState.Detached;
                return;
            }

            await _broadcaster.BroadcastAsync(tenantId, userId, new NotificationRealtimeDto
            {
                Id = notification.Id,
                Type = notification.Type,
                Title = notification.Title,
                Message = notification.Message,
                EntityType = notification.EntityType,
                EntityId = notification.EntityId,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt
            });
        }


        private static bool IsDedupViolation(DbUpdateException ex)
        {
            return ex.InnerException is Npgsql.PostgresException pgEx
                && pgEx.SqlState == "23505"
                && pgEx.ConstraintName == "IX_notifications_dedup";
        }

        // ── Threshold sweep, called by the background job ──────────────────
        public async Task RunThresholdChecksAsync(Guid tenantId, Guid userId)
        {
            var now = DateTimeOffset.UtcNow;

            // ── 1. Conversations waiting 12+ hours ─────────────────────
            var followUpCutoff = now.AddHours(-12);
            var waitingConvs = await _context.Conversations
                .Where(c => c.TenantId == tenantId
                         && c.DeletedAt == null
                         && c.Status == "open"
                         && c.LastMessageAt <= followUpCutoff)

                .OrderBy(c => c.LastMessageAt)
                .Select(c => new { c.Id, c.CustomerName, c.LastMessagePreview, c.LastMessageAt })
                .Take(10)
                .ToListAsync();
            _logger.LogInformation(
            "Found {Count} waiting conversations",
            waitingConvs.Count);

            foreach (var conv in waitingConvs)
            {
                var hrs = (int)(now - conv.LastMessageAt!.Value).TotalHours;
                await NotifyAsync(tenantId, userId, "follow_up_needed",
                    $"Follow-up needed — {conv.CustomerName ?? "Customer"}",
                    $"No reply for {hrs}h. Last: \"{Truncate(conv.LastMessagePreview, 60)}\"",
                    "conversation", conv.Id);
            }

            // ── 2. Orders stuck in received 2+ hours ──────────────────
            var stuckCutoff = now.AddHours(-2);
            var stuckOrders = await _context.Orders
                .Where(o => o.TenantId == tenantId
                         && o.CurrentState == "received"
                         && o.CreatedAt <= stuckCutoff)
                // FIXED — oldest stuck orders first.
                .OrderBy(o => o.CreatedAt)
                .Select(o => new { o.Id, o.OrderNumber, CustomerName = o.Customer.Name })
                .Take(10)
                .ToListAsync();
            _logger.LogInformation(
            "Found {Count} stuck orders",
            stuckOrders.Count);
            foreach (var order in stuckOrders)
            {
                await NotifyAsync(tenantId, userId, "order_stuck",
                    "Order not confirmed",
                    $"Order #{order.OrderNumber} from {order.CustomerName ?? "customer"} hasn't been confirmed",
                    "order", order.Id);
            }

            // ── 3. Out of stock ────────────────────────────────────────
            var outOfStock = await _context.ProductVariantSizeStocks
                .Where(s => s.TenantId == tenantId
                         && s.StockQuantity == 0
                         && s.ProductVariant.DeletedAt == null
                         && s.ProductVariant.Status == "active")
                // FIXED — stable ordering by product name so results are predictable.
                .OrderBy(s => s.ProductVariant.Product.Name)
                .Select(s => new { s.Id, ProductName = s.ProductVariant.Product.Name, s.SizeLabel, ProductId = s.ProductVariant.ProductId })
                .Take(10)
                .ToListAsync();
            _logger.LogInformation(
            "Found {Count} out of stock items",
            outOfStock.Count);

            foreach (var item in outOfStock)
            {
                await NotifyAsync(tenantId, userId, "out_of_stock",
                    "Product out of stock 🚨",
                    $"{item.ProductName} — Size {item.SizeLabel} is out of stock",
                    "product", item.ProductId);
            }

            // ── 4. Low stock ───────────────────────────────────────────
            var lowStock = await _context.ProductVariantSizeStocks
                .Where(s => s.TenantId == tenantId
                         && s.StockQuantity > 0
                         && s.StockQuantity <= s.ProductVariant.LowStockThreshold
                         && s.ProductVariant.DeletedAt == null
                         && s.ProductVariant.Status == "active")
                // FIXED — surface the most urgent (lowest remaining stock) first.
                .OrderBy(s => s.StockQuantity)
                .Select(s => new { s.Id, ProductName = s.ProductVariant.Product.Name, s.SizeLabel, s.StockQuantity, ProductId = s.ProductVariant.ProductId })
                .Take(10)
                .ToListAsync();
            _logger.LogInformation(
            "Found {Count} low stock items",
            lowStock.Count);

            foreach (var item in lowStock)
            {
                await NotifyAsync(tenantId, userId, "low_stock",
                    "Low stock warning",
                    $"{item.ProductName} — Size {item.SizeLabel} has only {item.StockQuantity} left",
                    "product", item.ProductId);
            }

            // ── 5. At-risk customers (90+ days inactive, weekly reminder) ─
            var atRiskCutoff = now.AddMinutes(-1);
            var atRiskCustomers = await _context.Customers
                .Where(c => c.TenantId == tenantId
                         && c.DeletedAt == null
                         && c.TotalOrders > 0
                         && c.LastActiveAt != null
                         && c.LastActiveAt <= atRiskCutoff)
                // FIXED — longest-inactive customers first.
                .OrderBy(c => c.LastActiveAt)
                .Select(c => new { c.Id, c.Name, c.LastActiveAt })
                .Take(5)
                .ToListAsync();


            foreach (var customer in atRiskCustomers)
            {
                var alreadyThisWeek = await _context.Notifications
                    .AnyAsync(n => n.TenantId == tenantId
                                && n.UserId == userId
                                && n.EntityId == customer.Id
                                && n.Type == "at_risk_customer"
                                && n.CreatedAt >= now.AddDays(-7));
                if (alreadyThisWeek) continue;

                var daysAgo = (int)(now - customer.LastActiveAt!.Value).TotalDays;
                await NotifyAsync(tenantId, userId, "at_risk_customer",
                    "Customer at risk",
                    $"{customer.Name ?? "A customer"} hasn't ordered in {daysAgo} days",
                    "customer", customer.Id);
            }

            // ── 6. Potential sale lost (interest but no order 48h) ─────
            var saleLostCutoff = now.AddHours(-48);
            var potentialLost = await _context.Conversations
                .Where(c => c.TenantId == tenantId
                         && c.DeletedAt == null
                         && c.Status == "open"
                         && c.LastMessageAt <= saleLostCutoff
                         && !c.Customer.Orders.Any(o =>
                             o.CreatedAt >= c.CreatedAt &&
                             o.CurrentState != "cancelled"))
                // FIXED — oldest / most overdue conversations first.
                .OrderBy(c => c.LastMessageAt)
                .Select(c => new { c.Id, c.CustomerName, c.LastMessageAt })
                .Take(5)
                .ToListAsync();

            foreach (var conv in potentialLost)
            {
                await NotifyAsync(tenantId, userId, "potential_sale_lost",
                    "Potential sale at risk",
                    $"{conv.CustomerName ?? "A customer"} showed interest but hasn't ordered in 48h",
                    "conversation", conv.Id);
            }

            // ── 7. Unread messages spike (10+) ─────────────────────────
            var totalUnread = await _context.Conversations
                .Where(c => c.TenantId == tenantId
                         && c.DeletedAt == null
                         && c.UnreadCount > 0)
                .SumAsync(c => (int?)c.UnreadCount) ?? 0;

            if (totalUnread >= 10)
            {
                await NotifyAsync(tenantId, userId, "inbox_overload",
                    "Inbox needs attention",
                    $"You have {totalUnread} unread messages waiting for replies",
                    "conversation", null);
            }

            // ── 9. Channel disconnected ────────────────────────────────
            var disconnectedChannels = await _context.Channels
                .Where(c => c.TenantId == tenantId
                         && c.DeletedAt == null
                         && (c.Status == "disconnected" || c.Status == "expired" || c.Status == "error"))
                .Select(c => new { c.Id, c.Type, c.Status })
                .ToListAsync();

            foreach (var channel in disconnectedChannels)
            {
                await NotifyAsync(tenantId, userId, "channel_disconnected",
                    $"{channel.Type} disconnected 🔌",
                    $"Your {channel.Type} account is {channel.Status} — messages won't be received",
                    "channel", channel.Id);
            }


        }

        private static string Truncate(string? text, int maxLength)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Length <= maxLength ? text : text[..maxLength] + "...";
        }
    }
}