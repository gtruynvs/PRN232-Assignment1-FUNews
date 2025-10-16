using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Services
{
    public class CookieAuthenticationAttribute : Attribute, IAuthorizationFilter
    {
        public string? Roles { get; set; }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var cookieAuth = context.HttpContext.RequestServices.GetRequiredService<CookieAuthenticationService>();
            
            if (!cookieAuth.IsAuthenticated(context.HttpContext))
            {
                context.Result = new RedirectToPageResult("/Auth/Login");
                return;
            }

            if (!string.IsNullOrEmpty(Roles))
            {
                var userRole = cookieAuth.GetUserRole(context.HttpContext);
                var allowedRoles = Roles.Split(',', StringSplitOptions.RemoveEmptyEntries);
                
                if (string.IsNullOrEmpty(userRole) || !allowedRoles.Any(role => role.Trim().Equals(userRole, StringComparison.OrdinalIgnoreCase)))
                {
                    context.Result = new RedirectToPageResult("/Auth/AccessDenied");
                    return;
                }
            }
        }
    }
}
