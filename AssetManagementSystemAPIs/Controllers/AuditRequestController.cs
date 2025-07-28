using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditRequestController : ControllerBase
    {
        private readonly IAuditRequestService _auditRequestService;

        public AuditRequestController(IAuditRequestService auditRequestService)
        {
            _auditRequestService = auditRequestService;
        }

        [HttpGet("GetAllAuditRequests")]
        [PermissionAuthorize("Audit & Physical Verification", "View")]
        public IActionResult GetAllAuditRequests()
        {
            var audits = _auditRequestService.GetAllAuditRequests();
            return Ok(new { success = true, data = audits });
        }

        [HttpGet("GetAuditRequestById/{id}")]
        [PermissionAuthorize("Audit & Physical Verification", "View")]
        public IActionResult GetAuditRequestById(int id)
        {
            var audit = _auditRequestService.GetAuditRequestById(id);
            if (audit == null)
                return NotFound(new { success = false, message = "Audit request not found" });

            return Ok(new { success = true, data = audit });
        }

        [HttpPost("AddAuditRequest")]
        [PermissionAuthorize("Audit & Physical Verification", "Add")]
        public IActionResult AddAuditRequest([FromBody] AuditRequest auditRequest)
        {
            if (string.IsNullOrWhiteSpace(auditRequest.AuditName))
                return BadRequest(new { success = false, message = "Audit name is required" });

            if (auditRequest.StartDate > auditRequest.EndDate)
                return BadRequest(new { success = false, message = "Start date cannot be after end date" });

            bool result = _auditRequestService.AddAuditRequest(auditRequest);
            return result
                ? Ok(new { success = true, message = "Audit request added successfully" })
                : BadRequest(new { success = false, message = "Failed to add audit request" });
        }

        [HttpPut("UpdateAuditRequest")]
        [PermissionAuthorize("Audit & Physical Verification", "Edit")]
        public IActionResult UpdateAuditRequest([FromBody] AuditRequest auditRequest)
        {
            if (auditRequest.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Audit Request ID" });

            bool result = _auditRequestService.UpdateAuditRequest(auditRequest);
            return result
                ? Ok(new { success = true, message = "Audit request updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update audit request" });
        }

        [HttpDelete("DeleteAuditRequest/{id}")]
        [PermissionAuthorize("Audit & Physical Verification", "Delete")]
        public IActionResult DeleteAuditRequest(int id)
        {
            bool result = _auditRequestService.DeleteAuditRequest(id);
            return result
                ? Ok(new { success = true, message = "Audit request deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete audit request" });
        }
    }
}

//Pragya