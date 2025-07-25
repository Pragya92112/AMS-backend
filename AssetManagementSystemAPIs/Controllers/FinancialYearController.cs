using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinancialYearController : ControllerBase
    {
        private readonly IFinancialYearService _financialYearService;

        public FinancialYearController(IFinancialYearService financialYearService)
        {
            _financialYearService = financialYearService;
        }

        [HttpGet("GetAllFinancialYears")]
        [PermissionAuthorize("Financial Year", "View")]
        public IActionResult GetAllFinancialYears()
        {
            var years = _financialYearService.GetAllFinancialYears();
            return Ok(new { success = true, data = years });
        }

        [HttpGet("GetFinancialYearById/{id}")]
        [PermissionAuthorize("Financial Year", "View")]
        public IActionResult GetFinancialYearById(int id)
        {
            var year = _financialYearService.GetFinancialYearById(id);
            if (year == null)
                return NotFound(new { success = false, message = "Financial Year not found" });

            return Ok(new { success = true, data = year });
        }

        [HttpPost("AddFinancialYear")]
        [PermissionAuthorize("Financial Year", "Add")]
        public IActionResult AddFinancialYear([FromBody] FinancialYear year)
        {
            if (string.IsNullOrWhiteSpace(year.FinancialYearName))
                return BadRequest(new { success = false, message = "Financial Year name is required" });

            bool result = _financialYearService.AddFinancialYear(year);
            return result
                ? Ok(new { success = true, message = "Financial Year added successfully" })
                : BadRequest(new { success = false, message = "Failed to add Financial Year" });
        }

        [HttpPut("UpdateFinancialYear")]
        [PermissionAuthorize("Financial Year", "Edit")]
        public IActionResult UpdateFinancialYear([FromBody] FinancialYear year)
        {
            if (year.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Financial Year ID" });

            bool result = _financialYearService.UpdateFinancialYear(year);
            return result
                ? Ok(new { success = true, message = "Financial Year updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update Financial Year" });
        }

        [HttpDelete("DeleteFinancialYear/{id}")]
        [PermissionAuthorize("Financial Year", "Delete")]
        public IActionResult DeleteFinancialYear(int id)
        {
            bool result = _financialYearService.DeleteFinancialYear(id);
            return result
                ? Ok(new { success = true, message = "Financial Year deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete Financial Year" });
        }
    }
}
//Pragya