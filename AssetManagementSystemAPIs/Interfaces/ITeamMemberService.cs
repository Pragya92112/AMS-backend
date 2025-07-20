using AssetManagementSystemAPIs.Entities;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface ITeamMemberService
    {
        IEnumerable<TeamMember> GetAllUsers();
        TeamMember GetUserById(int id);
        bool AddUser(TeamMember user);
        bool UpdateUser(TeamMember user);
        bool DeleteUser(int id);
    }
}

//Ujjwal