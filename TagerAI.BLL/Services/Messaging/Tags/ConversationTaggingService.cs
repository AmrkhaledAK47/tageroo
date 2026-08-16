using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using TagerAI.BLL.Services.Messaging.Tags;
using TagerAI.Common.Constants;
using TagerAI.DAL.Exceptions;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Messaging.Tags;

public class ConversationTaggingService : IConversationTaggingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ConversationTaggingService> _logger;

    public ConversationTaggingService(IUnitOfWork unitOfWork, ILogger<ConversationTaggingService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task ApplyTagAsync(Guid tenantId, Guid conversationId, string tagKey, string source, CancellationToken ct = default)
    {
        string defaultColor = tagKey switch
        {
            ConversationTagKeys.Urgent => "#dc3545", // red
            ConversationTagKeys.NeedsManualAttention => "#fd7e14", // orange
            _ => "#6c757d" // default grey
        };

        int attempts = 0;
        const int maxAttempts = 3;
        bool success = false;
        
        while (!success)
        {
            attempts++;
            var tag = await _unitOfWork.ConversationTags.GetOrCreateTagAsync(tenantId, tagKey, defaultColor, ct);
            var relation = await _unitOfWork.ConversationTags.ApplyRelationIfNotExistsAsync(tenantId, conversationId, tag.Id, source, ct);
            
            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
                success = true;
                
                _logger.LogInformation(
                    "Applied tag {TagKey} to conversation {ConversationId} for tenant {TenantId}", 
                    tagKey, conversationId, tenantId);
            }
            catch (DbUpdateException exception) when (exception.InnerException is PostgresException pgEx 
                && pgEx.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                bool isExpectedConstraint = string.Equals(pgEx.ConstraintName, "IX_conversation_tags_tenant_name", StringComparison.OrdinalIgnoreCase) ||
                                            string.Equals(pgEx.ConstraintName, "pk_conversation_tag_relations", StringComparison.OrdinalIgnoreCase);

                if (!isExpectedConstraint || attempts >= maxAttempts)
                {
                    throw;
                }

                _logger.LogWarning(
                    "Concurrency conflict on constraint {ConstraintName} while creating tag {TagKey} for tenant {TenantId}. Retrying (Attempt {Attempt} of {MaxAttempts}).", 
                    pgEx.ConstraintName, tagKey, tenantId, attempts, maxAttempts);

                // Concurrency conflict occurred on either the Tag (tenant, name) or the Relation (conversation, tag).
                // We detach the entities we tried to insert so they don't block the next retry.
                _unitOfWork.ConversationTags.DetachTag(tag);
                if (relation != null)
                {
                    _unitOfWork.ConversationTags.DetachRelation(relation);
                }
            }
        }
    }
}
