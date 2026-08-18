using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models.Messaging;
using Microsoft.EntityFrameworkCore;

namespace TagerAI.DAL.Repositories.Messaging
{
    public class ConversationSummaryRepository : IConversationSummaryRepository
    {
        private readonly AppDbContext _context;

        public ConversationSummaryRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<ConversationSummary?> GetByConversationIdAsync(
            Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
        {
            return _context.ConversationSummaries
                .FirstOrDefaultAsync(cs => cs.TenantId == tenantId && cs.ConversationId == conversationId, cancellationToken);
        }

        public async Task UpsertAsync(
            Guid tenantId, Guid conversationId, string summary, CancellationToken cancellationToken = default)
        {
            var existing = await _context.ConversationSummaries
                .FirstOrDefaultAsync(cs => cs.TenantId == tenantId && cs.ConversationId == conversationId, cancellationToken);

            if (existing is null)
            {
                _context.ConversationSummaries.Add(new ConversationSummary
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    ConversationId = conversationId,
                    Summary = summary
                });
            }
            else
            {
                existing.Summary = summary;
                // CreatedAt/UpdatedAt are handled automatically by AppDbContext.SaveChangesAsync's
                // IHasTimestamps loop — no need to touch them here.
            }

            // No SaveChangesAsync call here on purpose — the calling Orchestrator owns the commit,
            // per the project's Repository/UoW convention.
        }
    }
    }
