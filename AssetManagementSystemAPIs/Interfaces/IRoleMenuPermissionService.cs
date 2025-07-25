using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IRoleMenuPermissionService
    {
        IEnumerable<RoleMenuPermission> GetPermissionsByRole(int roleId);
        List<RoleMenuPermissionView> GetRoleMenuPermissionsWithMenuNames(int roleId);

        bool UpdatePermissions(int roleId, List<RoleMenuPermission> permissions);
    }
}

//Ujjwal