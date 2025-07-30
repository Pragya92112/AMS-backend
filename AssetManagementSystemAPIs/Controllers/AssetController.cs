using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        [HttpGet("GetAllAssets")]
        [PermissionAuthorize("Asset List", "View")]
        public IActionResult GetAllAssets()
        {
            var assets = _assetService.GetAllAssets();
            return Ok(new { success = true, data = assets });
        }

        [HttpGet("GetAssetById/{id}")]
        [PermissionAuthorize("Asset List", "View")]
        public IActionResult GetAssetById(int id)
        {
            var asset = _assetService.GetAssetById(id);
            if (asset == null)
                return NotFound(new { success = false, message = "Asset not found" });

            return Ok(new { success = true, data = asset });
        }

        [HttpPost("AddAsset")]
        [PermissionAuthorize("Asset List", "Add")]
        public IActionResult AddAsset([FromBody] Asset asset)
        {
            if (string.IsNullOrWhiteSpace(asset.AssetName))
                return BadRequest(new { success = false, message = "Asset name is required" });

            bool result = _assetService.AddAsset(asset);
            return result
                ? Ok(new { success = true, message = "Asset added successfully" })
                : BadRequest(new { success = false, message = "Failed to add asset" });
        }

        [HttpPut("UpdateAsset")]
        [PermissionAuthorize("Asset List", "Edit")]
        public IActionResult UpdateAsset([FromBody] Asset asset)
        {
            if (asset.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Asset ID" });

            bool result = _assetService.UpdateAsset(asset);
            return result
                ? Ok(new { success = true, message = "Asset updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update asset" });
        }

        [HttpDelete("DeleteAsset/{id}")]
        [PermissionAuthorize("Asset List", "Delete")]
        public IActionResult DeleteAsset(int id)
        {
            bool result = _assetService.DeleteAsset(id);
            return result
                ? Ok(new { success = true, message = "Asset deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete asset" });
        }

        [HttpGet("GetAllAssetsWithDetails")]
        [PermissionAuthorize("Asset List", "View")]
        public IActionResult GetAllAssetsWithDetails()
        {
            var assets = _assetService.GetAllAssetsWithDetails();
            return Ok(new { success = true, data = assets });
        }

    }
}
//pragya