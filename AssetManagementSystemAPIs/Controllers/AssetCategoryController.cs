using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetCategoryController : ControllerBase
    {
        private readonly IAssetCategoryService _categoryService;

        public AssetCategoryController(IAssetCategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("GetAllCategories")]
        [PermissionAuthorize("Asset Category", "View")]
        public IActionResult GetAllCategories()
        {
            var categories = _categoryService.GetAllCategories();
            return Ok(new { success = true, data = categories });
        }

        [HttpGet("GetCategoryById/{id}")]
        [PermissionAuthorize("Asset Category", "View")]
        public IActionResult GetCategoryById(int id)
        {
            var category = _categoryService.GetCategoryById(id);
            if (category == null)
                return NotFound(new { success = false, message = "Asset category not found" });

            return Ok(new { success = true, data = category });
        }

        [HttpPost("AddCategory")]
        [PermissionAuthorize("Asset Category", "Add")]
        public IActionResult AddCategory([FromBody] AssetCategory category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                return BadRequest(new { success = false, message = "Name is required" });

            if (string.IsNullOrWhiteSpace(category.CategoryCode))
                return BadRequest(new { success = false, message = "Category code is required" });

            bool result = _categoryService.AddCategory(category);
            return result
                ? Ok(new { success = true, message = "Asset category added successfully" })
                : BadRequest(new { success = false, message = "Failed to add asset category" });
        }

        [HttpPut("UpdateCategory")]
        [PermissionAuthorize("Asset Category", "Edit")]
        public IActionResult UpdateCategory([FromBody] AssetCategory category)
        {
            if (category.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Asset Category ID" });

            bool result = _categoryService.UpdateCategory(category);
            return result
                ? Ok(new { success = true, message = "Asset category updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update asset category" });
        }

        [HttpDelete("DeleteCategory/{id}")]
        [PermissionAuthorize("Asset Category", "Delete")]
        public IActionResult DeleteCategory(int id)
        {
            bool result = _categoryService.DeleteCategory(id);
            return result
                ? Ok(new { success = true, message = "Asset category deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete asset category" });
        }
    }
}

//pragya