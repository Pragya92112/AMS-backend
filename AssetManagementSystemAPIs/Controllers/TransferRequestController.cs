using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransferRequestController : ControllerBase
    {
        private readonly ITransferRequestService _transferRequestService;

        public TransferRequestController(ITransferRequestService transferRequestService)
        {
            _transferRequestService = transferRequestService;
        }

        [HttpGet("GetAllTransferRequests")]
        [PermissionAuthorize("Transfer Request", "View")]
        public IActionResult GetAllTransferRequests()
        {
            var requests = _transferRequestService.GetAllTransferRequests();
            return Ok(new { success = true, data = requests });
        }

        [HttpGet("GetTransferRequestById/{id}")]
        [PermissionAuthorize("Transfer Request", "View")]
        public IActionResult GetTransferRequestById(int id)
        {
            var request = _transferRequestService.GetTransferRequestById(id);
            if (request == null)
                return NotFound(new { success = false, message = "Transfer Request not found" });

            return Ok(new { success = true, data = request });
        }

        [HttpPost("AddTransferRequest")]
        [PermissionAuthorize("Transfer Request", "Add")]
        public IActionResult AddTransferRequest([FromBody] TransferRequest request)
        {
            if (request.TransferDate == default)
                return BadRequest(new { success = false, message = "Transfer date is required" });

            bool result = _transferRequestService.AddTransferRequest(request);
            return result
                ? Ok(new { success = true, message = "Transfer Request added successfully" })
                : BadRequest(new { success = false, message = "Failed to add transfer request" });
        }

        [HttpPut("UpdateTransferRequest")]
        [PermissionAuthorize("Transfer Request", "Edit")]
        public IActionResult UpdateTransferRequest([FromBody] TransferRequest request)
        {
            if (request.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Transfer Request ID" });

            bool result = _transferRequestService.UpdateTransferRequest(request);
            return result
                ? Ok(new { success = true, message = "Transfer Request updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update transfer request" });
        }

        [HttpDelete("DeleteTransferRequest/{id}")]
        [PermissionAuthorize("Transfer Request", "Delete")]
        public IActionResult DeleteTransferRequest(int id)
        {
            bool result = _transferRequestService.DeleteTransferRequest(id);
            return result
                ? Ok(new { success = true, message = "Transfer Request deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete transfer request" });
        }
    }
}
//Pragya