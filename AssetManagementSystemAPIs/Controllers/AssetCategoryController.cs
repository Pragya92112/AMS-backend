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
            return Ok(categories);
        }

        [HttpGet("GetCategoryById/{id}")]
        [PermissionAuthorize("Asset Category", "View")]
        public IActionResult GetCategoryById(int id)
        {
            var category = _categoryService.GetCategoryById(id);
            if (category == null)
                return NotFound("Asset category not found");
            return Ok(category);
        }

        [HttpPost("AddCategory")]
        [PermissionAuthorize("Asset Category", "Add")]
        public IActionResult AddCategory([FromBody] AssetCategory category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                return BadRequest("Name is required");
            if (string.IsNullOrWhiteSpace(category.CategoryCode))
                return BadRequest("Category code is required");

            bool result = _categoryService.AddCategory(category);
            if (result)
                return Ok("Asset category added successfully");
            return BadRequest("Failed to add asset category");
        }

        [HttpPut("UpdateCategory")]
        [PermissionAuthorize("Asset Category", "Edit")]
        public IActionResult UpdateCategory([FromBody] AssetCategory category)
        {
            if (category.ID <= 0)
                return BadRequest("Invalid Asset Category ID");

            bool result = _categoryService.UpdateCategory(category);
            if (result)
                return Ok("Asset category updated successfully");
            return BadRequest("Failed to update asset category");
        }

        [HttpDelete("DeleteCategory/{id}")]
        [PermissionAuthorize("Asset Category", "Delete")]
        public IActionResult DeleteCategory(int id)
        {
            bool result = _categoryService.DeleteCategory(id);
            if (result)
                return Ok("Asset category deleted successfully");
            return BadRequest("Failed to delete asset category");
        }
    }
}
