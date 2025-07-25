using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AssetManagementSystemAPIs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;

        public MenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet("GetAllMenus")]
        [PermissionAuthorize("Menu", "View")]
        public IActionResult GetAllMenus()
        {
            var menus = _menuService.GetAllMenus();
            return Ok(new { success = true, data = menus });
        }

        [HttpGet("GetMenuById/{id}")]
        [PermissionAuthorize("Menu", "View")]
        public IActionResult GetMenuById(int id)
        {
            var menu = _menuService.GetMenuById(id);
            if (menu == null)
                return NotFound(new { success = false, message = "Menu not found" });

            return Ok(new { success = true, data = menu });
        }

        [HttpPost("AddMenu")]
        [PermissionAuthorize("Menu", "Add")]
        public IActionResult AddMenu([FromBody] MenuMaster menu)
        {
            if (string.IsNullOrWhiteSpace(menu.MenuName))
                return BadRequest(new { success = false, message = "Menu Name is required" });

            var result = _menuService.AddMenu(menu);
            return result
                ? Ok(new { success = true, message = "Menu added successfully" })
                : BadRequest(new { success = false, message = "Failed to add menu" });
        }

        [HttpPut("UpdateMenu")]
        [PermissionAuthorize("Menu", "Edit")]
        public IActionResult UpdateMenu([FromBody] MenuMaster menu)
        {
            if (menu.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Menu ID" });

            var result = _menuService.UpdateMenu(menu);
            return result
                ? Ok(new { success = true, message = "Menu updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update menu" });
        }

        [HttpDelete("DeleteMenu/{id}")]
        [PermissionAuthorize("Menu", "Delete")]
        public IActionResult DeleteMenu(int id)
        {
            var result = _menuService.DeleteMenu(id);
            return result
                ? Ok(new { success = true, message = "Menu deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete menu" });
        }

        [HttpGet("GetLoggedInUserMenu")]
        public IActionResult GetLoggedInUserMenu()
        {
            var roleClaim = HttpContext.User.FindFirst(ClaimTypes.Role);
            if (roleClaim == null)
                return Unauthorized(new { success = false, message = "Invalid token - role missing" });

            int roleId = Convert.ToInt32(roleClaim.Value);
            var menuList = _menuService.GetUserMenus(roleId);
            return Ok(new { success = true, data = menuList });
        }
    }
}
//Ujjwal