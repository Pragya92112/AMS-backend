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
            return Ok(menus);
        }

        [HttpGet("GetMenuById/{id}")]
        [PermissionAuthorize("Menu", "View")]
        public IActionResult GetMenuById(int id)
        {
            var menu = _menuService.GetMenuById(id);
            if (menu == null) return NotFound("Menu not found");
            return Ok(menu);
        }

        [HttpPost("AddMenu")]
        [PermissionAuthorize("Menu", "Add")]
        public IActionResult AddMenu([FromBody] MenuMaster menu)
        {
            if (string.IsNullOrWhiteSpace(menu.MenuName))
                return BadRequest("Menu Name is required");

            var result = _menuService.AddMenu(menu);
            return result ? Ok("Menu Added Successfully") : BadRequest("Failed to add Menu");
        }

        [HttpPut("UpdateMenu")]
        [PermissionAuthorize("Menu", "Edit")]
        public IActionResult UpdateMenu([FromBody] MenuMaster menu)
        {
            if (menu.ID <= 0)
                return BadRequest("Invalid Menu ID");

            var result = _menuService.UpdateMenu(menu);
            return result ? Ok("Menu Updated Successfully") : BadRequest("Failed to update Menu");
        }

        [HttpDelete("DeleteMenu/{id}")]
        [PermissionAuthorize("Menu", "Delete")]
        public IActionResult DeleteMenu(int id)
        {
            var result = _menuService.DeleteMenu(id);
            return result ? Ok("Menu Deleted Successfully") : BadRequest("Failed to delete Menu");
        }

        [HttpGet("GetLoggedInUserMenu")]
        public IActionResult GetLoggedInUserMenu()
        {
            var roleClaim = HttpContext.User.FindFirst(ClaimTypes.Role);
            if (roleClaim == null) return Unauthorized("Invalid token - role missing");

            int roleId = Convert.ToInt32(roleClaim.Value);
            var menuList = _menuService.GetUserMenus(roleId);
            return Ok(menuList);
        }
    }
}
