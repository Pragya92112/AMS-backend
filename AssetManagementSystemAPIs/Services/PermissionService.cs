using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Security.Claims;

namespace AssetManagementSystemAPIs.Services
{
    public class PermissionService : IPermissionService
    {
        public bool HasPermission(HttpContext context, string menuName, string action)
        {
            var permissions = GetPermissionsFromToken(context);
            var menuPermission = permissions.FirstOrDefault(p =>
                string.Equals(p.MenuName, menuName, StringComparison.OrdinalIgnoreCase));

            if (menuPermission == null) return false;

            return action.ToLower() switch
            {
                "view" => menuPermission.CanView,
                "add" => menuPermission.CanAdd,
                "edit" => menuPermission.CanEdit,
                "delete" => menuPermission.CanDelete,
                _ => false
            };
        }

        public List<RolePermissionWithMenuNameDTO> GetPermissionsFromToken(HttpContext context)
        {
            var claim = context.User.FindFirst("Permissions");
            if (claim == null) return new List<RolePermissionWithMenuNameDTO>();

            return JsonConvert.DeserializeObject<List<RolePermissionWithMenuNameDTO>>(claim.Value);
        }
    }
}
