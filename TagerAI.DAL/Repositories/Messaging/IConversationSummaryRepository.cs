using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Models.Messaging;

namespace TagerAI.DAL.Repositories.Messaging
{
    public interface IConversationSummaryRepository
    {
        Task<ConversationSummary?> GetByConversationIdAsync(
            Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);

        // Adds a new row, or updates the existing one in place if a summary already exists for this conversation.
        Task UpsertAsync(
            Guid tenantId, Guid conversationId, string summary, CancellationToken cancellationToken = default);
    }
}
