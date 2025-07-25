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
        [PermissionAuthorize("Asset", "View")]
        public IActionResult GetAllAssets()
        {
            var assets = _assetService.GetAllAssets();
            return Ok(assets);
        }

        [HttpGet("GetAssetById/{id}")]
        [PermissionAuthorize("Asset", "View")]
        public IActionResult GetAssetById(int id)
        {
            var asset = _assetService.GetAssetById(id);
            if (asset == null)
                return NotFound("Asset not found");
            return Ok(asset);
        }

        [HttpPost("AddAsset")]
        [PermissionAuthorize("Asset", "Add")]
        public IActionResult AddAsset([FromBody] Asset asset)
        {
            if (string.IsNullOrWhiteSpace(asset.AssetName))
                return BadRequest("Asset name is required");

            bool result = _assetService.AddAsset(asset);
            if (result)
                return Ok("Asset added successfully");
            return BadRequest("Failed to add asset");
        }

        [HttpPut("UpdateAsset")]
        [PermissionAuthorize("Asset", "Edit")]
        public IActionResult UpdateAsset([FromBody] Asset asset)
        {
            if (asset.ID <= 0)
                return BadRequest("Invalid Asset ID");

            bool result = _assetService.UpdateAsset(asset);
            if (result)
                return Ok("Asset updated successfully");
            return BadRequest("Failed to update asset");
        }

        [HttpDelete("DeleteAsset/{id}")]
        [PermissionAuthorize("Asset", "Delete")]
        public IActionResult DeleteAsset(int id)
        {
            bool result = _assetService.DeleteAsset(id);
            if (result)
                return Ok("Asset deleted successfully");
            return BadRequest("Failed to delete asset");
        }
    }
}


//pragya