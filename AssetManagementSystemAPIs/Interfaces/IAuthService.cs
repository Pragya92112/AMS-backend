using AssetManagementSystemAPIs.Entities;

namespace AssetManagementSystemAPIs.Interfaces
{

    public interface IAuthService
    {
        TeamMember Authenticate(string email, string password);
        string GenerateJwtToken(TeamMember user);
    }
}


//Ujjwal