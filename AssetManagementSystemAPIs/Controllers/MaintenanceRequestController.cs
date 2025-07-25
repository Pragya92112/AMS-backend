using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceRequestController : ControllerBase
    {
        private readonly IMaintenanceRequestService _maintenanceRequestService;

        public MaintenanceRequestController(IMaintenanceRequestService maintenanceRequestService)
        {
            _maintenanceRequestService = maintenanceRequestService;
        }

        [HttpGet("GetAllRequests")]
        [PermissionAuthorize("Maintenance Request", "View")]
        public IActionResult GetAllRequests()
        {
            var requests = _maintenanceRequestService.GetAllMaintenanceRequests();
            return Ok(new { success = true, data = requests });
        }

        [HttpGet("GetRequestById/{id}")]
        [PermissionAuthorize("Maintenance Request", "View")]
        public IActionResult GetRequestById(int id)
        {
            var request = _maintenanceRequestService.GetMaintenanceRequestById(id);
            if (request == null)
                return NotFound(new { success = false, message = "Maintenance request not found" });

            return Ok(new { success = true, data = request });
        }

        [HttpPost("AddRequest")]
        [PermissionAuthorize("Maintenance Request", "Add")]
        public IActionResult AddRequest([FromBody] MaintenanceRequest request)
        {
            if (request.FromLocationID <= 0 || request.AssignedUserID <= 0 || string.IsNullOrWhiteSpace(request.Frequency))
                return BadRequest(new { success = false, message = "Missing required fields" });

            bool result = _maintenanceRequestService.AddMaintenanceRequest(request);
            return result
                ? Ok(new { success = true, message = "Maintenance request added successfully" })
                : BadRequest(new { success = false, message = "Failed to add request" });
        }

        [HttpPut("UpdateRequest")]
        [PermissionAuthorize("Maintenance Request", "Edit")]
        public IActionResult UpdateRequest([FromBody] MaintenanceRequest request)
        {
            if (request.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Request ID" });

            bool result = _maintenanceRequestService.UpdateMaintenanceRequest(request);
            return result
                ? Ok(new { success = true, message = "Request updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update request" });
        }

        [HttpDelete("DeleteRequest/{id}")]
        [PermissionAuthorize("Maintenance Request", "Delete")]
        public IActionResult DeleteRequest(int id)
        {
            bool result = _maintenanceRequestService.DeleteMaintenanceRequest(id);
            return result
                ? Ok(new { success = true, message = "Request deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete request" });
        }
    }
}

//pragya