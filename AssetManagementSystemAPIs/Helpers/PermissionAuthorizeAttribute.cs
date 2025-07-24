using AssetManagementSystemAPIs.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace AssetManagementSystemAPIs.Helpers
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class PermissionAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _menuName;
        private readonly string _action;

        public PermissionAuthorizeAttribute(string menuName, string action)
        {
            _menuName = menuName;
            _action = action;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var permissionService = context.HttpContext.RequestServices.GetService(typeof(IPermissionService)) as IPermissionService;

            if (permissionService == null || !permissionService.HasPermission(context.HttpContext, _menuName, _action))
            {
                context.Result = new JsonResult(new { message = "Access denied: missing permission." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }

    }
}
