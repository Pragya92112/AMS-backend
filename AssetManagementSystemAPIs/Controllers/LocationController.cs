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
            return Ok(locations);
        }

        [HttpGet("GetLocationById/{id}")]
        [PermissionAuthorize("Location", "View")]
        public IActionResult GetLocationById(int id)
        {
            var location = _locationService.GetLocationById(id);
            if (location == null)
                return NotFound("Location not found");
            return Ok(location);
        }

        [HttpPost("AddLocation")]
        [PermissionAuthorize("Location", "Add")]
        public IActionResult AddLocation([FromBody] Location location)
        {
            if (string.IsNullOrWhiteSpace(location.LocationName))
                return BadRequest("Location name is required");

            bool result = _locationService.AddLocation(location);
            if (result)
                return Ok("Location added successfully");
            return BadRequest("Failed to add location");
        }

        [HttpPut("UpdateLocation")]
        [PermissionAuthorize("Location", "Edit")]
        public IActionResult UpdateLocation([FromBody] Location location)
        {
            if (location.ID <= 0)
                return BadRequest("Invalid Location ID");

            bool result = _locationService.UpdateLocation(location);
            if (result)
                return Ok("Location updated successfully");
            return BadRequest("Failed to update location");
        }

        [HttpDelete("DeleteLocation/{id}")]
        [PermissionAuthorize("Location", "Delete")]
        public IActionResult DeleteLocation(int id)
        {
            bool result = _locationService.DeleteLocation(id);
            if (result)
                return Ok("Location deleted successfully");
            return BadRequest("Failed to delete location");
        }
    }
}

//pragya