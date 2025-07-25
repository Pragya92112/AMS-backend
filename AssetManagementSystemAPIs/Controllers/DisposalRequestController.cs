using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisposalRequestController : ControllerBase
    {
        private readonly IDisposalRequestService _disposalRequestService;

        public DisposalRequestController(IDisposalRequestService disposalRequestService)
        {
            _disposalRequestService = disposalRequestService;
        }

        [HttpGet("GetAllDisposalRequests")]
        [PermissionAuthorize("Disposal Request", "View")]
        public IActionResult GetAllDisposalRequests()
        {
            var requests = _disposalRequestService.GetAllDisposalRequests();
            return Ok(new { success = true, data = requests });
        }

        [HttpGet("GetDisposalRequestById/{id}")]
        [PermissionAuthorize("Disposal Request", "View")]
        public IActionResult GetDisposalRequestById(int id)
        {
            var request = _disposalRequestService.GetDisposalRequestById(id);
            if (request == null)
                return NotFound(new { success = false, message = "Disposal request not found" });

            return Ok(new { success = true, data = request });
        }

        [HttpPost("AddDisposalRequest")]
        [PermissionAuthorize("Disposal Request", "Add")]
        public IActionResult AddDisposalRequest([FromBody] DisposalRequest disposalRequest)
        {
            if (string.IsNullOrWhiteSpace(disposalRequest.DisposalType))
                return BadRequest(new { success = false, message = "Disposal type is required" });

            if (disposalRequest.DisposalDate == default)
                return BadRequest(new { success = false, message = "Disposal date is required" });

            bool result = _disposalRequestService.AddDisposalRequest(disposalRequest);
            return result
                ? Ok(new { success = true, message = "Disposal request added successfully" })
                : BadRequest(new { success = false, message = "Failed to add disposal request" });
        }

        [HttpPut("UpdateDisposalRequest")]
        [PermissionAuthorize("Disposal Request", "Edit")]
        public IActionResult UpdateDisposalRequest([FromBody] DisposalRequest disposalRequest)
        {
            if (disposalRequest.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Disposal Request ID" });

            bool result = _disposalRequestService.UpdateDisposalRequest(disposalRequest);
            return result
                ? Ok(new { success = true, message = "Disposal request updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update disposal request" });
        }

        [HttpDelete("DeleteDisposalRequest/{id}")]
        [PermissionAuthorize("Disposal Request", "Delete")]
        public IActionResult DeleteDisposalRequest(int id)
        {
            bool result = _disposalRequestService.DeleteDisposalRequest(id);
            return result
                ? Ok(new { success = true, message = "Disposal request deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete disposal request" });
        }
    }
}

//pragya