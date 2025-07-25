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
            return Ok(years);
        }

        [HttpGet("GetFinancialYearById/{id}")]
        [PermissionAuthorize("Financial Year", "View")]
        public IActionResult GetFinancialYearById(int id)
        {
            var year = _financialYearService.GetFinancialYearById(id);
            if (year == null)
                return NotFound("Financial Year not found");
            return Ok(year);
        }

        [HttpPost("AddFinancialYear")]
        [PermissionAuthorize("Financial Year", "Add")]
        public IActionResult AddFinancialYear([FromBody] FinancialYear year)
        {
            if (string.IsNullOrWhiteSpace(year.FinancialYearName))
                return BadRequest("Financial Year name is required");

            bool result = _financialYearService.AddFinancialYear(year);
            if (result)
                return Ok("Financial Year added successfully");
            return BadRequest("Failed to add Financial Year");
        }

        [HttpPut("UpdateFinancialYear")]
        [PermissionAuthorize("Financial Year", "Edit")]
        public IActionResult UpdateFinancialYear([FromBody] FinancialYear year)
        {
            if (year.ID <= 0)
                return BadRequest("Invalid Financial Year ID");

            bool result = _financialYearService.UpdateFinancialYear(year);
            if (result)
                return Ok("Financial Year updated successfully");
            return BadRequest("Failed to update Financial Year");
        }

        [HttpDelete("DeleteFinancialYear/{id}")]
        [PermissionAuthorize("Financial Year", "Delete")]
        public IActionResult DeleteFinancialYear(int id)
        {
            bool result = _financialYearService.DeleteFinancialYear(id);
            if (result)
                return Ok("Financial Year deleted successfully");
            return BadRequest("Failed to delete Financial Year");
        }
    }
}


//pragya