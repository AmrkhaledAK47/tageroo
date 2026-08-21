using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Customers;
using TagerAI.BLL.Services.CustomerTags;
using TagerAI.Common.DTOs.Customer;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Customer
{
    [ApiController]
    [Route("api/customers")]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly ICustomerTagService _customerTagService;

        public CustomerController(
            ICustomerService customerService,
            ICustomerTagService customerTagService)
        {
            _customerService = customerService;
            _customerTagService = customerTagService;
        }

        // GET /api/customers?search=ahmed&page=1&pageSize=20
        [HttpGet]
        public async Task<IActionResult> GetCustomers([FromQuery] CustomerQueryDto query)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized(GeneralResult<bool>.Fail(
                    Errors.Unauthorized("No tenant context", "NoTenantContext")));

            var result = await _customerService.GetCustomersAsync(tenantId.Value, query);
            return Ok(result);
        }

        // GET /api/customers/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCustomerProfile(Guid id)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized(GeneralResult<bool>.Fail(
                    Errors.Unauthorized("No tenant context", "NoTenantContext")));

            var result = await _customerService.GetCustomerProfileAsync(tenantId.Value, id);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        // PATCH /api/customers/{id}/notes
        [HttpPatch("{id:guid}/notes")]
        public async Task<IActionResult> UpdateNotes(Guid id, [FromBody] UpdateCustomerNotesDto dto)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized();

            var result = await _customerService.UpdateNotesAsync(tenantId.Value, id, dto);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        // PUT /api/customers/{id}/tags
        [HttpPut("{id:guid}/tags")]
        public async Task<IActionResult> UpdateTags(Guid id, [FromBody] UpdateCustomerTagsDto dto)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized();

            var result = await _customerService.UpdateTagsAsync(tenantId.Value, id, dto);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        // GET /api/customers/tags
        [HttpGet("tags")]
        public async Task<IActionResult> GetTags()
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized();

            var result = await _customerTagService.GetTagsAsync(tenantId.Value);
            return Ok(result);
        }

        // POST /api/customers/tags
        [HttpPost("tags")]
        public async Task<IActionResult> CreateTag([FromBody] CreateCustomerTagDto dto)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized();

            var result = await _customerTagService.CreateTagAsync(tenantId.Value, dto);
            if (!result.Success)
                return Conflict(result);

            return Created(string.Empty, result);
        }

        // DELETE /api/customers/tags/{tagId}
        [HttpDelete("tags/{tagId:guid}")]
        public async Task<IActionResult> DeleteTag(Guid tagId)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized();

            var result = await _customerTagService.DeleteTagAsync(tenantId.Value, tagId);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> UpdateProfile(
        Guid id, [FromBody] UpdateCustomerProfileDto dto)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized(GeneralResult<bool>.Fail(
                    Errors.Unauthorized("No tenant context", "NoTenantContext")));

            var result = await _customerService.UpdateProfileAsync(tenantId.Value, id, dto);
            if (!result.Success)
            {
                if (result.Errors.Any(e => e.Code == "DuplicatePhone"))
                    return Conflict(result);
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}
