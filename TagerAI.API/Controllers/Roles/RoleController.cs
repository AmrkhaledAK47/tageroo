using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TagerAI.Common.Constants;
using TagerAI.Common.DTOs.Role;


namespace TagerAI.API.Controllers.Roles
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = PlatformRoles.Admin)]
    public class RolesController : ControllerBase
    {

        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public RolesController(RoleManager<IdentityRole<Guid>> roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] RoleCreateDto roleCreateDto)
        {
            // Check for duplicate role name
            var existingRole = await _roleManager.FindByNameAsync(roleCreateDto.Name);
            if (existingRole != null)
                return Conflict($"Role '{roleCreateDto.Name}' already exists.");

            var role = new IdentityRole<Guid>
            {
                Id = Guid.NewGuid(),
                Name = roleCreateDto.Name
            };

            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { role.Id, role.Name });
        }
    }

}

