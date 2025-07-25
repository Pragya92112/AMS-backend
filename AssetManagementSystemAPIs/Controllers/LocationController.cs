using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet("GetAllLocations")]
        [PermissionAuthorize("Location", "View")]
        public IActionResult GetAllLocations()
        {
            var locations = _locationService.GetAllLocations();
            return Ok(new { success = true, data = locations });
        }

        [HttpGet("GetLocationById/{id}")]
        [PermissionAuthorize("Location", "View")]
        public IActionResult GetLocationById(int id)
        {
            var location = _locationService.GetLocationById(id);
            if (location == null)
                return NotFound(new { success = false, message = "Location not found" });

            return Ok(new { success = true, data = location });
        }

        [HttpPost("AddLocation")]
        [PermissionAuthorize("Location", "Add")]
        public IActionResult AddLocation([FromBody] Location location)
        {
            if (string.IsNullOrWhiteSpace(location.LocationName))
                return BadRequest(new { success = false, message = "Location name is required" });

            bool result = _locationService.AddLocation(location);
            return result
                ? Ok(new { success = true, message = "Location added successfully" })
                : BadRequest(new { success = false, message = "Failed to add location" });
        }

        [HttpPut("UpdateLocation")]
        [PermissionAuthorize("Location", "Edit")]
        public IActionResult UpdateLocation([FromBody] Location location)
        {
            if (location.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Location ID" });

            bool result = _locationService.UpdateLocation(location);
            return result
                ? Ok(new { success = true, message = "Location updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update location" });
        }

        [HttpDelete("DeleteLocation/{id}")]
        [PermissionAuthorize("Location", "Delete")]
        public IActionResult DeleteLocation(int id)
        {
            bool result = _locationService.DeleteLocation(id);
            return result
                ? Ok(new { success = true, message = "Location deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete location" });
        }
    }
}
//Pragya