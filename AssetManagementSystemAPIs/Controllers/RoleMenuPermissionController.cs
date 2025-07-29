using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleMenuPermissionController : ControllerBase
    {
        private readonly IRoleMenuPermissionService _service;

        public RoleMenuPermissionController(IRoleMenuPermissionService service)
        {
            _service = service;
        }

        [HttpGet("GetByRole/{roleId}")]
        public IActionResult GetByRole(int roleId)
        {
            var result = _service.GetPermissionsByRole(roleId);
            return Ok(result);
        }

        [HttpPost("UpdatePermissions/{roleId}")]
        public IActionResult UpdatePermissions(int roleId, [FromBody] List<RoleMenuPermission> permissions)
        {
            var result = _service.UpdatePermissions(roleId, permissions);
            return result ? Ok("Permissions updated successfully") : BadRequest("Failed to update permissions");
        }

        // ✅ New Method: Get Menus with Permission Flags and Names for UI
        [HttpGet("GetPermissionView/{roleId}")]
        public IActionResult GetPermissionView(int roleId)
        {
            var result = _service.GetRoleMenuPermissionsWithMenuNames(roleId);
            return Ok(result);
        }

        [HttpPut("UpdatePermissionView/{roleId}")]
        public IActionResult UpdatePermissionView(int roleId, [FromBody] List<RoleMenuPermissionView> permissionViews)
        {
            var newPermissions = new List<RoleMenuPermission>();

            foreach (var item in permissionViews)
            {
                newPermissions.Add(new RoleMenuPermission
                {
                    RoleID = roleId,
                    MenuID = item.MenuID,
                    CanView = item.CanView,
                    CanAdd = item.CanAdd,
                    CanEdit = item.CanEdit,
                    CanDelete = item.CanDelete
                });
            }

            var result = _service.UpdatePermissions(roleId, newPermissions);
            return result ? Ok("Permissions Updated successfully") : BadRequest("Failed to update permissions");
        }







    }
}
//Ujjwal