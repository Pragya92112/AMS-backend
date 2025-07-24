using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubLocationController : ControllerBase
    {
        private readonly ISubLocationService _subLocationService;

        public SubLocationController(ISubLocationService subLocationService)
        {
            _subLocationService = subLocationService;
        }

        [HttpGet("GetAllSubLocations")]
        [PermissionAuthorize("Sub Location", "View")]
        public IActionResult GetAllSubLocations()
        {
            var subLocations = _subLocationService.GetAllSubLocations();
            return Ok(subLocations);
        }

        [HttpGet("GetSubLocationById/{id}")]
        [PermissionAuthorize("Sub Location", "View")]
        public IActionResult GetSubLocationById(int id)
        {
            var subLocation = _subLocationService.GetSubLocationById(id);
            if (subLocation == null)
                return NotFound("SubLocation not found");
            return Ok(subLocation);
        }

        [HttpPost("AddSubLocation")]
        [PermissionAuthorize("Sub Location", "Add")]
        public IActionResult AddSubLocation([FromBody] SubLocation subLocation)
        {
            if (string.IsNullOrWhiteSpace(subLocation.SubLocationName))
                return BadRequest("SubLocation name is required");

            bool result = _subLocationService.AddSubLocation(subLocation);
            if (result)
                return Ok("SubLocation added successfully");
            return BadRequest("Failed to add sublocation");
        }

        [HttpPut("UpdateSubLocation")]
        [PermissionAuthorize("Sub Location", "Edit")]
        public IActionResult UpdateSubLocation([FromBody] SubLocation subLocation)
        {
            if (subLocation.ID <= 0)
                return BadRequest("Invalid SubLocation ID");

            bool result = _subLocationService.UpdateSubLocation(subLocation);
            if (result)
                return Ok("SubLocation updated successfully");
            return BadRequest("Failed to update sublocation");
        }

        [HttpDelete("DeleteSubLocation/{id}")]
        [PermissionAuthorize("Sub Location", "Delete")]
        public IActionResult DeleteSubLocation(int id)
        {
            bool result = _subLocationService.DeleteSubLocation(id);
            if (result)
                return Ok("SubLocation deleted successfully");
            return BadRequest("Failed to delete sublocation");
        }
    }
}


//pragya