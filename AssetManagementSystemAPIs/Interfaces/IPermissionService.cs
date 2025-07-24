using AssetManagementSystemAPIs.Entities;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IPermissionService
    {
        bool HasPermission(HttpContext context, string menuName, string action);
        List<RolePermissionWithMenuNameDTO> GetPermissionsFromToken(HttpContext context);
    }
}
