using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Repositories.Messaging;
using static TagerAI.BLL.DTOs.Channels.ConversationTagDto;

namespace TagerAI.BLL.Services.Channels
{
    
    public class ConversationTagService : IConversationTagService
    {
        private readonly IConversationTagRepository _tagRepo;

        public ConversationTagService(IConversationTagRepository tagRepo)
        {
            _tagRepo = tagRepo;
        }

        public async Task<GeneralResult<List<TagDto>>> GetTagsAsync(Guid tenantId)
        {
            var tags = await _tagRepo.GetTagsForTenantAsync(tenantId);
            var dtos = tags.Select(t => new TagDto(t.Id, t.Name, t.Color, t.IsSystem)).ToList();
            return GeneralResult<List<TagDto>>.Ok(dtos);
        }

        public async Task<GeneralResult<TagDto>> CreateTagAsync(Guid tenantId, CreateTagDto dto, Guid userId)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return GeneralResult<TagDto>.Fail(
                    new Error("Validation", "NameRequired", "Tag name is required."));
            }
            if (string.IsNullOrWhiteSpace(dto.Color) || !Regex.IsMatch(dto.Color, "^#[0-9A-Fa-f]{6}$"))
            {
                return GeneralResult<TagDto>.Fail(
                    new Error("Validation", "InvalidColor", "Color must be a valid hex code, e.g. #DC2626."));
            }


            try
            {

              var tag = await _tagRepo.CreateTagAsync(tenantId, dto.Name.Trim(), dto.Color, userId);
                return GeneralResult<TagDto>.Ok(new TagDto(tag.Id, tag.Name, tag.Color, tag.IsSystem));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); // temporary — prints full stack trace
                return GeneralResult<TagDto>.Fail(new Error("Failure", "Server.Unexpected", ex.Message));
            }

        }

        public async Task<GeneralResult<bool>> DeleteTagAsync(Guid tenantId, Guid tagId)
        {
            return await _tagRepo.DeleteTagAsync(tenantId, tagId);
        }

        // Public-facing: ignores any client-supplied source, always forces 'manual'
        public async Task<GeneralResult<bool>> AssignTagAsync(
            Guid tenantId, Guid conversationId, Guid tagId, AssignTagDto dto, Guid userId)
        {
            await _tagRepo.AssignTagToConversationAsync(
                tenantId, conversationId, tagId, source: "manual", confidence: null, assignedBy: userId);

            return GeneralResult<bool>.Ok(true);
        }

        public async Task<GeneralResult<bool>> RemoveTagAsync(Guid tenantId, Guid conversationId, Guid tagId)
        {
            await _tagRepo.RemoveTagFromConversationAsync(tenantId, conversationId, tagId);
            return GeneralResult<bool>.Ok(true);
        }
    }
}
