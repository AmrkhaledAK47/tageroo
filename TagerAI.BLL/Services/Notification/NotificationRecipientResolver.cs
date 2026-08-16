using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models.Tenancy.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Notifications;

public class NotificationRecipientResolver : INotificationRecipientResolver
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<NotificationRecipientResolver> _logger;

    public NotificationRecipientResolver(
        IUnitOfWork unitOfWork,
        ILogger<NotificationRecipientResolver> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Guid?> ResolveRecipientAsync(Guid tenantId, Guid conversationId, CancellationToken ct = default)
    {
        var conversation = await _unitOfWork.Conversations
            .GetByIdAsync(tenantId, conversationId, ct)
            .ConfigureAwait(false);

        if (conversation?.AssignedTo.HasValue == true)
        {
            return conversation.AssignedTo.Value;
        }

        var ownerMembership = await _unitOfWork.TenantMemberships
            .GetQueryable()
            .Where(m => m.TenantId == tenantId && m.Role == TenantRoles.Owner && m.Status == MembershipStatuses.Active)
            .OrderBy(m => m.CreatedAt)
            .FirstOrDefaultAsync(ct)
            .ConfigureAwait(false);

        if (ownerMembership != null)
        {
            return ownerMembership.UserId;
        }

        _logger.LogWarning(
            "NotificationRecipientResolver: No assigned user or active owner found for Tenant {TenantId}, Conversation {ConversationId}",
            tenantId, conversationId);

        return null;
    }
}
