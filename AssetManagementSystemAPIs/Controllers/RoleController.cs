using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet("GetAllRoles")]
        [PermissionAuthorize("Role & Permission", "View")]
        public IActionResult GetAllRoles()
        {
            var roles = _roleService.GetAllRoles();
            return Ok(roles);
        }

        [HttpGet("GetRoleById/{id}")]
        [Authorize]

        public IActionResult GetRoleById(int id)
        {
            var role = _roleService.GetRoleById(id);
            if (role == null)
                return NotFound("Role not found");
            return Ok(role);
        }

        [HttpPost("AddRole")]
        [PermissionAuthorize("Role & Permission", "Add")]
        public IActionResult AddRole([FromBody] Role role)
        {
            if (string.IsNullOrWhiteSpace(role.RoleName))
                return BadRequest("Role name is required");

            bool result = _roleService.AddRole(role);
            if (result)
                return Ok("Role added successfully");
            return BadRequest("Failed to add role");
        }

        [HttpPut("UpdateRole")]
        [PermissionAuthorize("Role & Permission", "Edit")]
        public IActionResult UpdateRole([FromBody] Role role)
        {
            if (role.ID <= 0)
                return BadRequest("Invalid Role ID");

            bool result = _roleService.UpdateRole(role);
            if (result)
                return Ok("Role updated successfully");
            return BadRequest("Failed to update role");
        }

        [HttpDelete("DeleteRole/{id}")]
        [PermissionAuthorize("Role & Permission", "Delete")]
        public IActionResult DeleteRole(int id)
        {
            bool result = _roleService.DeleteRole(id);
            if (result)
                return Ok("Role deleted successfully");
            return BadRequest("Failed to delete role");
        }
    }
}
//Ujjwal