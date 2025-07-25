using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConditionController : ControllerBase
    {
        private readonly IConditionService _conditionService;

        public ConditionController(IConditionService conditionService)
        {
            _conditionService = conditionService;
        }

        [HttpGet("GetAllConditions")]
        [PermissionAuthorize("Asset Condition", "View")]
        public IActionResult GetAllConditions()
        {
            var conditions = _conditionService.GetAllConditions();
            return Ok(new { success = true, data = conditions });
        }

        [HttpGet("GetConditionById/{id}")]
        [PermissionAuthorize("Asset Condition", "View")]
        public IActionResult GetConditionById(int id)
        {
            var condition = _conditionService.GetConditionById(id);
            if (condition == null)
                return NotFound(new { success = false, message = "Condition not found" });

            return Ok(new { success = true, data = condition });
        }

        [HttpPost("AddCondition")]
        [PermissionAuthorize("Asset Condition", "Add")]
        public IActionResult AddCondition([FromBody] Condition condition)
        {
            if (string.IsNullOrWhiteSpace(condition.Name))
                return BadRequest(new { success = false, message = "Condition name is required" });

            bool result = _conditionService.AddCondition(condition);
            return result
                ? Ok(new { success = true, message = "Condition added successfully" })
                : BadRequest(new { success = false, message = "Failed to add condition" });
        }

        [HttpPut("UpdateCondition")]
        [PermissionAuthorize("Asset Condition", "Edit")]
        public IActionResult UpdateCondition([FromBody] Condition condition)
        {
            if (condition.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Condition ID" });

            bool result = _conditionService.UpdateCondition(condition);
            return result
                ? Ok(new { success = true, message = "Condition updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update condition" });
        }

        [HttpDelete("DeleteCondition/{id}")]
        [PermissionAuthorize("Asset Condition", "Delete")]
        public IActionResult DeleteCondition(int id)
        {
            bool result = _conditionService.DeleteCondition(id);
            return result
                ? Ok(new { success = true, message = "Condition deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete condition" });
        }
    }
}
//Pragya