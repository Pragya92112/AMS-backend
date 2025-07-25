using AssetManagementSystemAPIs.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            var user = _authService.Authenticate(login.Email, login.Password);
            if (user == null)
                return Unauthorized(new { success = false, message = "Invalid credentials" });

            var token = _authService.GenerateJwtToken(user);
            var permissions = _authService.GetRolePermissions(user.RoleID);

            return Ok(new
            {
                success = true,
                message = "Login successful",
                data = new
                {
                    token,
                    user.ID,
                    user.FirstName,
                    user.RoleID,
                    permissions
                }
            });
        }
    }

    public class LoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
//Ujjwal