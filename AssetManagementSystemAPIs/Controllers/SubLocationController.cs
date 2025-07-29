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
            return Ok(new { success = true, data = subLocations });
        }

        [HttpGet("GetSubLocationById/{id}")]
        [PermissionAuthorize("Sub Location", "View")]
        public IActionResult GetSubLocationById(int id)
        {
            var subLocation = _subLocationService.GetSubLocationById(id);
            if (subLocation == null)
                return NotFound(new { success = false, message = "SubLocation not found" });

            return Ok(new { success = true, data = subLocation });
        }

        [HttpPost("AddSubLocation")]
        [PermissionAuthorize("Sub Location", "Add")]
        public IActionResult AddSubLocation([FromBody] SubLocation subLocation)
        {
            if (string.IsNullOrWhiteSpace(subLocation.SubLocationName))
                return BadRequest(new { success = false, message = "SubLocation name is required" });

            bool result = _subLocationService.AddSubLocation(subLocation);
            return result
                ? Ok(new { success = true, message = "SubLocation added successfully" })
                : BadRequest(new { success = false, message = "Failed to add sublocation" });
        }

        [HttpPut("UpdateSubLocation")]
        [PermissionAuthorize("Sub Location", "Edit")]
        public IActionResult UpdateSubLocation([FromBody] SubLocation subLocation)
        {
            if (subLocation.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid SubLocation ID" });

            bool result = _subLocationService.UpdateSubLocation(subLocation);
            return result
                ? Ok(new { success = true, message = "SubLocation updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update sublocation" });
        }

        [HttpDelete("DeleteSubLocation/{id}")]
        [PermissionAuthorize("Sub Location", "Delete")]
        public IActionResult DeleteSubLocation(int id)
        {
            bool result = _subLocationService.DeleteSubLocation(id);
            return result
                ? Ok(new { success = true, message = "SubLocation deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete sublocation" });
        }


        [HttpGet("GetSubLocationsByLocationId/{locationId}")]
        [PermissionAuthorize("Sub Location", "View")]
        public IActionResult GetSubLocationsByLocationId(int locationId)
        {
            var subLocations = _subLocationService.GetSubLocationsByLocationId(locationId);
            return Ok(new { success = true, data = subLocations });
        }

    }
}
//Pragya