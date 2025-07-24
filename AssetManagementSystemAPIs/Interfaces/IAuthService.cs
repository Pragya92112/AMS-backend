using AssetManagementSystemAPIs.Entities;

namespace AssetManagementSystemAPIs.Interfaces
{

    public interface IAuthService
    {
        TeamMember Authenticate(string email, string password);
        List<RolePermissionWithMenuNameDTO> GetRolePermissions(int roleId);

        string GenerateJwtToken(TeamMember user);
    }
}


//Ujjwal