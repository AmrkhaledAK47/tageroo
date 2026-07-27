using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TagerAI.BLL.Extensions;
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

        //private Guid? TenantId =>
        //    Guid.TryParse(User.FindFirstValue("tenant_id"), out var id) ? id : null;

        //private Guid UserId =>
        //    Guid.Parse(User.FindFirstValue("user_id")!); // adjust claim name to your auth setup

        [HttpGet("tags/conversations")]
        public async Task<IActionResult> GetTags()
        {
            var TenantId = User.GetTenantId();

            
            if (TenantId is null) return Unauthorized(new { Message = "Tenant not found!" });

            var result = await _tagService.GetTagsAsync(TenantId.Value);
            return Ok(result);
        }

        [HttpPost("tags/conversations")]
        public async Task<IActionResult> CreateTag([FromBody] CreateTagDto dto)
        {
            var tenantId = User.GetTenantId();
            var UserId = User.GetUserId();

            if (tenantId is null || UserId == Guid.Empty)
            {
                return Unauthorized();
            }

            var result = await _tagService.CreateTagAsync(tenantId.Value, dto, UserId);
            if (!result.Success) return BadRequest(result.Errors);

            return Ok(result);
        }

        [HttpDelete("tags/conversations/{tagId}")]
        public async Task<IActionResult> DeleteTag(Guid tagId)
        {
            var TenantId = User.GetTenantId();

            if (TenantId is null)
            {
                return Unauthorized();
            }

            if (TenantId is null) return BadRequest(new { Message = "Tenant not found!" });

            var result = await _tagService.DeleteTagAsync(TenantId.Value, tagId);
            if (!result.Success) return BadRequest(result.Errors);

            return Ok(result);
        }

        [HttpPost("conversations/{conversationId}/tags/{tagId}")]
        public async Task<IActionResult> AssignTag(Guid conversationId, Guid tagId, [FromBody] AssignTagDto dto)
        {
            var TenantId = User.GetTenantId();
            var UserId = User.GetUserId();

            if (TenantId is null || UserId == Guid.Empty)
            {
                return Unauthorized();
            }

            if (TenantId is null) return BadRequest(new { Message = "Tenant not found!" });

            var result = await _tagService.AssignTagAsync(TenantId.Value, conversationId, tagId, dto, UserId);
            if (!result.Success) return BadRequest(result.Errors);

            return Ok(result);
        }

        [HttpDelete("conversations/{conversationId}/tags/{tagId}")]
        public async Task<IActionResult> RemoveTag([FromQuery] Guid conversationId, [FromQuery]  Guid tagId)
        {
            var TenantId = User.GetTenantId();

            if (TenantId is null)
            {
                return Unauthorized();
            }
            var result = await _tagService.RemoveTagAsync(TenantId.Value, conversationId, tagId);
            if (!result.Success) return BadRequest(result.Errors);

            return Ok(result);
        }
    }
}
