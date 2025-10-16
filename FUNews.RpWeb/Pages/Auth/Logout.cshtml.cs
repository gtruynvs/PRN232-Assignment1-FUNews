using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Auth
{
    public class LogoutModel : PageModel
    {
        private readonly CookieAuthenticationService _cookieAuth;

        public LogoutModel(CookieAuthenticationService cookieAuth)
        {
            _cookieAuth = cookieAuth;
        }

        public IActionResult OnGetAsync()
        {
            _cookieAuth.ClearAuthenticationCookie(HttpContext);
            return RedirectToPage("/Public/Index");
        }
    }
}
