using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TagerAI.BLL.Services.Channels.Interfaces;
using static TagerAI.BLL.DTOs.Channels.ConversationTagDto;

namespace TagerAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConversationTagsController : ControllerBase
    {
        private readonly IConversationTagService _tagService;

        public ConversationTagsController(IConversationTagService tagService)
        {
            _tagService = tagService;
        }

        private Guid? TenantId =>
            Guid.TryParse(User.FindFirstValue("tenant_id"), out var id) ? id : null;

        private Guid UserId =>
            Guid.Parse(User.FindFirstValue("user_id")!); // adjust claim name to your auth setup

        [HttpGet("tags/conversations")]
        public async Task<IActionResult> GetTags()
        {
            if (TenantId is null) return BadRequest(new { Message = "Tenant not found!" });

            var result = await _tagService.GetTagsAsync(TenantId.Value);
            return Ok(result.Data);
        }

        [HttpPost("tags/conversations")]
        public async Task<IActionResult> CreateTag([FromBody] CreateTagDto dto)
        {
            if (TenantId is null) return BadRequest(new { Message = "Tenant not found!" });

            var result = await _tagService.CreateTagAsync(TenantId.Value, dto, UserId);
            if (!result.Success) return BadRequest(result.Errors);

            return Ok(result.Data);
        }

        [HttpDelete("tags/conversations/{tagId}")]
        public async Task<IActionResult> DeleteTag(Guid tagId)
        {
            if (TenantId is null) return BadRequest(new { Message = "Tenant not found!" });

            var result = await _tagService.DeleteTagAsync(TenantId.Value, tagId);
            if (!result.Success) return BadRequest(result.Errors);

            return NoContent();
        }

        [HttpPost("conversations/{conversationId}/tags/{tagId}")]
        public async Task<IActionResult> AssignTag(Guid conversationId, Guid tagId, [FromBody] AssignTagDto dto)
        {
            if (TenantId is null) return BadRequest(new { Message = "Tenant not found!" });

            var result = await _tagService.AssignTagAsync(TenantId.Value, conversationId, tagId, dto, UserId);
            if (!result.Success) return BadRequest(result.Errors);

            return NoContent();
        }

        [HttpDelete("conversations/{conversationId}/tags/{tagId}")]
        public async Task<IActionResult> RemoveTag(Guid conversationId, Guid tagId)
        {
            if (TenantId is null) return BadRequest(new { Message = "Tenant not found!" });

            var result = await _tagService.RemoveTagAsync(TenantId.Value, conversationId, tagId);
            if (!result.Success) return BadRequest(result.Errors);

            return NoContent();
        }
    }
}
