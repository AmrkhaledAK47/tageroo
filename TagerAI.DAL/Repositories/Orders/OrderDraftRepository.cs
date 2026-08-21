using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Orders;

public class OrderDraftRepository : IOrderDraftRepository
{
    private readonly AppDbContext _context;

    public OrderDraftRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDraft?> GetByConversationIdAsync(Guid conversationId, Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _context.OrderDrafts
            .OrderBy(d => d.Id)
            .FirstOrDefaultAsync(d => d.ConversationId == conversationId && d.TenantId == tenantId, cancellationToken);
    }

    public async Task<Conversation?> GetConversationWithCustomerAsync(Guid conversationId, Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .Include(c => c.Customer)
            .OrderBy(c => c.Id)
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.TenantId == tenantId, cancellationToken);
    }

    public async Task<Conversation?> GetConversationAsync(Guid conversationId, Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .OrderBy(c => c.Id)
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.TenantId == tenantId, cancellationToken);
    }

    public async Task<OrderDraft?> GetForUpdateAsync(Guid conversationId, Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _context.OrderDrafts
            .FromSqlInterpolated($"SELECT * FROM order_drafts WHERE conversation_id = {conversationId} AND tenant_id = {tenantId} FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(OrderDraft draft, CancellationToken cancellationToken = default)
    {
        await _context.OrderDrafts.AddAsync(draft, cancellationToken);
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
