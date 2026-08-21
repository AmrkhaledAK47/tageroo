using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.Common.GeneralResult;
using static TagerAI.BLL.DTOs.Channels.ConversationTagDto;

namespace TagerAI.BLL.Services.Channels.Interfaces
{
    public interface IConversationTagService
    {
        Task<GeneralResult<List<TagDto>>> GetTagsAsync(Guid tenantId);
        Task<GeneralResult<TagDto>> CreateTagAsync(Guid tenantId, CreateTagDto dto, Guid userId);
        Task<GeneralResult<bool>> DeleteTagAsync(Guid tenantId, Guid tagId);
        Task<GeneralResult<bool>> AssignTagAsync(Guid tenantId, Guid conversationId, Guid tagId, AssignTagDto dto, Guid userId);
        Task<GeneralResult<bool>> RemoveTagAsync(Guid tenantId, Guid conversationId, Guid tagId);
    }


}
