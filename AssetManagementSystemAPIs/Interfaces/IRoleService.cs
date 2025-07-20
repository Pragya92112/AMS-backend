using AssetManagementSystemAPIs.Entities;


namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IRoleService
    {
        IEnumerable<Role> GetAllRoles();
        Role GetRoleById(int id);
        bool AddRole(Role role);
        bool UpdateRole(Role role);
        bool DeleteRole(int id);
    }
}

//Ujjwal