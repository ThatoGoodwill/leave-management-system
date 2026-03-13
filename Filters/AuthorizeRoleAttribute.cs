using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using FIREBASEASPMVC.Services;
using System;

namespace FIREBASEASPMVC.Filters
{
    public class AuthorizeRoleAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _allowedRoles;

        public AuthorizeRoleAttribute(params string[] roles)
        {
            _allowedRoles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authService = context.HttpContext.RequestServices.GetService(typeof(IAuthService)) as IAuthService;

            if (authService == null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
                return;
            }

            var userSession = authService.GetCurrentUserAsync().Result;

            if (userSession?.IsAuthenticated != true)
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
                return;
            }

            bool isAuthorized = false;
            foreach (var role in _allowedRoles)
            {
                if (authService.IsUserInRole(role))
                {
                    isAuthorized = true;
                    break;
                }
            }

            if (!isAuthorized)
            {
                context.Result = new ForbidResult();
            }
        }
    }

    public class AuthorizeDepartmentAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _allowedDepartments;

        public AuthorizeDepartmentAttribute(params string[] departments)
        {
            _allowedDepartments = departments;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authService = context.HttpContext.RequestServices.GetService(typeof(IAuthService)) as IAuthService;
            var userSession = authService?.GetCurrentUserAsync().Result;

            if (userSession?.IsAuthenticated != true)
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
                return;
            }

            bool isAuthorized = false;
            foreach (var department in _allowedDepartments)
            {
                if (string.Equals(userSession.Department, department, StringComparison.OrdinalIgnoreCase))
                {
                    isAuthorized = true;
                    break;
                }
            }

            if (!isAuthorized)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}