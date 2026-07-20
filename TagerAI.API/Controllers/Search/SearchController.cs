using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Services.Search;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Search
{
    [ApiController]
    [Route("api/search")]
    [Authorize]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

      
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
                return Unauthorized(GeneralResult<bool>.Fail(
                    Errors.Unauthorized("No tenant context", "NoTenantContext")));

            var result = await _searchService.SearchAsync(tenantId.Value, q ?? string.Empty);
            return Ok(result);
        }
    }
}
