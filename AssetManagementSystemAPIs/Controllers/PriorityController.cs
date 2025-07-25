using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriorityController : ControllerBase
    {
        private readonly IPriorityService _priorityService;

        public PriorityController(IPriorityService priorityService)
        {
            _priorityService = priorityService;
        }

        [HttpGet("GetAllPriorities")]
        [PermissionAuthorize("Priority", "View")]
        public IActionResult GetAllPriorities()
        {
            var priorities = _priorityService.GetAllPriorities();
            return Ok(new { success = true, data = priorities });
        }

        [HttpGet("GetPriorityById/{id}")]
        [PermissionAuthorize("Priority", "View")]
        public IActionResult GetPriorityById(int id)
        {
            var priority = _priorityService.GetPriorityById(id);
            if (priority == null)
                return NotFound(new { success = false, message = "Priority not found" });

            return Ok(new { success = true, data = priority });
        }

        [HttpPost("AddPriority")]
        [PermissionAuthorize("Priority", "Add")]
        public IActionResult AddPriority([FromBody] Priority priority)
        {
            if (string.IsNullOrWhiteSpace(priority.Title))
                return BadRequest(new { success = false, message = "Priority title is required" });

            bool result = _priorityService.AddPriority(priority);
            return result
                ? Ok(new { success = true, message = "Priority added successfully" })
                : BadRequest(new { success = false, message = "Failed to add priority" });
        }

        [HttpPut("UpdatePriority")]
        [PermissionAuthorize("Priority", "Edit")]
        public IActionResult UpdatePriority([FromBody] Priority priority)
        {
            if (priority.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Priority ID" });

            bool result = _priorityService.UpdatePriority(priority);
            return result
                ? Ok(new { success = true, message = "Priority updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update priority" });
        }

        [HttpDelete("DeletePriority/{id}")]
        [PermissionAuthorize("Priority", "Delete")]
        public IActionResult DeletePriority(int id)
        {
            bool result = _priorityService.DeletePriority(id);
            return result
                ? Ok(new { success = true, message = "Priority deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete priority" });
        }
    }
}

//pragya