using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Services
{
    public class ViewAuthenticationService
    {
        private readonly CookieAuthenticationService _cookieAuth;

        public ViewAuthenticationService(CookieAuthenticationService cookieAuth)
        {
            _cookieAuth = cookieAuth;
        }

        public bool IsAuthenticated(HttpContext context)
        {
            return _cookieAuth.IsAuthenticated(context);
        }

        public string? GetUserName(HttpContext context)
        {
            return _cookieAuth.GetUserName(context);
        }

        public string? GetUserRole(HttpContext context)
        {
            return _cookieAuth.GetUserRole(context);
        }

        public bool IsAdmin(HttpContext context)
        {
            return GetUserRole(context) == "Admin";
        }

        public bool IsStaff(HttpContext context)
        {
            return GetUserRole(context) == "Staff";
        }

        public bool IsLecturer(HttpContext context)
        {
            return GetUserRole(context) == "Lecturer";
        }

        public bool IsAdminOrStaff(HttpContext context)
        {
            var role = GetUserRole(context);
            return role == "Admin" || role == "Staff";
        }
    }
}
