using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.IdentityModel.Tokens;
using MySql.Data.MySqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AssetManagementSystemAPIs.Services
{
    public class AuthService : IAuthService
    {
        private readonly string _connStr;
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public TeamMember Authenticate(string email, string password)
        {
            TeamMember user = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM TeamMember WHERE Email = @Email AND PasswordHash = @Password", conn);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                user = new TeamMember
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    FirstName = reader["FirstName"].ToString(),
                    LastName = reader["LastName"].ToString(),
                    Email = reader["Email"].ToString(),
                    RoleID = Convert.ToInt32(reader["RoleID"])
                };
            }
            return user;
        }

        public string GenerateJwtToken(TeamMember user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.RoleID.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}


//Ujjwal