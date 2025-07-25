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
            return Ok(requests);
        }

        [HttpGet("GetTransferRequestById/{id}")]
        [PermissionAuthorize("Transfer Request", "View")]
        public IActionResult GetTransferRequestById(int id)
        {
            var request = _transferRequestService.GetTransferRequestById(id);
            if (request == null)
                return NotFound("Transfer Request not found");
            return Ok(request);
        }

        [HttpPost("AddTransferRequest")]
        [PermissionAuthorize("Transfer Request", "Add")]
        public IActionResult AddTransferRequest([FromBody] TransferRequest request)
        {
            if (request.TransferDate == default)
                return BadRequest("Transfer date is required");

            bool result = _transferRequestService.AddTransferRequest(request);
            if (result)
                return Ok("Transfer Request added successfully");
            return BadRequest("Failed to add transfer request");
        }

        [HttpPut("UpdateTransferRequest")]
        [PermissionAuthorize("Transfer Request", "Edit")]
        public IActionResult UpdateTransferRequest([FromBody] TransferRequest request)
        {
            if (request.ID <= 0)
                return BadRequest("Invalid Transfer Request ID");

            bool result = _transferRequestService.UpdateTransferRequest(request);
            if (result)
                return Ok("Transfer Request updated successfully");
            return BadRequest("Failed to update transfer request");
        }

        [HttpDelete("DeleteTransferRequest/{id}")]
        [PermissionAuthorize("Transfer Request", "Delete")]
        public IActionResult DeleteTransferRequest(int id)
        {
            bool result = _transferRequestService.DeleteTransferRequest(id);
            if (result)
                return Ok("Transfer Request deleted successfully");
            return BadRequest("Failed to delete transfer request");
        }
    }
}

//pragya