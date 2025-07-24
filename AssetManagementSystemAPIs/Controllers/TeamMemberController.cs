using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamMemberController : ControllerBase
    {
        private readonly ITeamMemberService _service;

        public TeamMemberController(ITeamMemberService service)
        {
            _service = service;
        }

        [HttpGet("GetAll")]
        [PermissionAuthorize("TeamMember", "View")]
        public IActionResult GetAll()
        {
            var data = _service.GetAllUsers();
            return Ok(data);
        }

        [HttpGet("Get/{id}")]
        [PermissionAuthorize("TeamMember", "View")]
        public IActionResult Get(int id)
        {
            var data = _service.GetUserById(id);
            if (data == null) return NotFound("User not found");
            return Ok(data);
        }

        [HttpPost("Add")]
        [PermissionAuthorize("TeamMember", "Add")]
        public IActionResult Add([FromBody] TeamMember user)
        {
            if (string.IsNullOrEmpty(user.Email))
                return BadRequest("Email is required");

            var result = _service.AddUser(user);
            return result ? Ok("User added successfully") : BadRequest("Failed to add user");
        }

        [HttpPut("Update")]
        [PermissionAuthorize("TeamMember", "Edit")]
        public IActionResult Update([FromBody] TeamMember user)
        {
            if (user.ID <= 0)
                return BadRequest("Invalid User ID");

            var result = _service.UpdateUser(user);
            return result ? Ok("User updated successfully") : BadRequest("Failed to update user");
        }

        [HttpDelete("Delete/{id}")]
        [PermissionAuthorize("TeamMember", "Delete")]
        public IActionResult Delete(int id)
        {
            var result = _service.DeleteUser(id);
            return result ? Ok("User deleted successfully") : BadRequest("Failed to delete user");
        }
    }
}
