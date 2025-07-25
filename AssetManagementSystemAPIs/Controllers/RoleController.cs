using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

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
            return Ok(new { success = true, data = roles });
        }

        [HttpGet("GetRoleById/{id}")]
        [PermissionAuthorize("Role & Permission", "View")]
        public IActionResult GetRoleById(int id)
        {
            var role = _roleService.GetRoleById(id);
            if (role == null)
                return NotFound(new { success = false, message = "Role not found" });

            return Ok(new { success = true, data = role });
        }

        [HttpPost("AddRole")]
        [PermissionAuthorize("Role & Permission", "Add")]
        public IActionResult AddRole([FromBody] Role role)
        {
            if (string.IsNullOrWhiteSpace(role.RoleName))
                return BadRequest(new { success = false, message = "Role name is required" });

            bool result = _roleService.AddRole(role);
            return result
                ? Ok(new { success = true, message = "Role added successfully" })
                : BadRequest(new { success = false, message = "Failed to add role" });
        }

        [HttpPut("UpdateRole")]
        [PermissionAuthorize("Role & Permission", "Edit")]
        public IActionResult UpdateRole([FromBody] Role role)
        {
            if (role.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Role ID" });

            bool result = _roleService.UpdateRole(role);
            return result
                ? Ok(new { success = true, message = "Role updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update role" });
        }

        [HttpDelete("DeleteRole/{id}")]
        [PermissionAuthorize("Role & Permission", "Delete")]
        public IActionResult DeleteRole(int id)
        {
            bool result = _roleService.DeleteRole(id);
            return result
                ? Ok(new { success = true, message = "Role deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete role" });
        }
    }
}
//Ujjwal