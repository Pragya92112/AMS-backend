using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet("GetAllDepartments")]
        [PermissionAuthorize("Department", "View")]
        public IActionResult GetAllDepartments()
        {
            var departments = _departmentService.GetAllDepartments();
            return Ok(new { success = true, data = departments });
        }

        [HttpGet("GetDepartmentById/{id}")]
        [PermissionAuthorize("Department", "View")]
        public IActionResult GetDepartmentById(int id)
        {
            var department = _departmentService.GetDepartmentById(id);
            if (department == null)
                return NotFound(new { success = false, message = "Department not found" });

            return Ok(new { success = true, data = department });
        }

        [HttpPost("AddDepartment")]
        [PermissionAuthorize("Department", "Add")]
        public IActionResult AddDepartment([FromBody] Department department)
        {
            if (string.IsNullOrWhiteSpace(department.DepartmentName))
                return BadRequest(new { success = false, message = "Department name is required" });

            bool result = _departmentService.AddDepartment(department);
            return result
                ? Ok(new { success = true, message = "Department added successfully" })
                : BadRequest(new { success = false, message = "Failed to add department" });
        }

        [HttpPut("UpdateDepartment")]
        [PermissionAuthorize("Department", "Edit")]
        public IActionResult UpdateDepartment([FromBody] Department department)
        {
            if (department.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Department ID" });

            bool result = _departmentService.UpdateDepartment(department);
            return result
                ? Ok(new { success = true, message = "Department updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update department" });
        }

        [HttpDelete("DeleteDepartment/{id}")]
        [PermissionAuthorize("Department", "Delete")]
        public IActionResult DeleteDepartment(int id)
        {
            bool result = _departmentService.DeleteDepartment(id);
            return result
                ? Ok(new { success = true, message = "Department deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete department" });
        }
    }
}

//pragya