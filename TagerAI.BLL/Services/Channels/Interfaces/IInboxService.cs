using TagerAI.BLL.DTOs.Channels;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IInboxService
{
    Task<GeneralResult<PaginatedList<ConversationSummaryDto>>> GetConversationsAsync(Guid tenantId, Guid? channelId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<GeneralResult<UnreadCountDto>> GetUnreadCountAsync(Guid tenantId, Guid? channelId, CancellationToken cancellationToken = default);
    Task<GeneralResult<ConversationDetailsDto>> GetConversationAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);
    Task<GeneralResult<CursorPage<MessageDto>>> GetMessagesAsync(Guid tenantId, Guid conversationId, string? before, int pageSize, CancellationToken cancellationToken = default);
    Task<GeneralResult<ConversationReadDto>> MarkReadAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default);
    Task<GeneralResult<PaginatedList<ConversationSummaryDto>>> GetConversationsAsync(
        Guid tenantId,
        Guid? channelId,
        List<Guid>? tagIds,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

}
