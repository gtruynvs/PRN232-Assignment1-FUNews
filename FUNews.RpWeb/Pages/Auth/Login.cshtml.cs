using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly CookieAuthenticationService _cookieAuth;

        public LoginModel(ApiClient apiClient, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _cookieAuth = cookieAuth;
        }

        [BindProperty]
        public LoginDTO LoginDTO { get; set; } = new();

        public IActionResult OnGet()
        {
            if (_cookieAuth.IsAuthenticated(HttpContext))
            {
                return RedirectToPage("/Public/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var response = await _apiClient.LoginAsync(LoginDTO);

                if (response?.Success == true && response.Account != null)
                {
                    // Store user information in encrypted cookie
                    _cookieAuth.SetAuthenticationCookie(
                        HttpContext,
                        response.Account.AccountId.ToString(),
                        response.Account.AccountName ?? "",
                        response.Account.RoleName ?? "User"
                    );

                    TempData["Success"] = "Login successful!";
                    
                    // Redirect based on role
                    return response.Account.AccountRole switch
                    {
                        0 => RedirectToPage("/Admin/Dashboard"), // Admin
                        1 => RedirectToPage("/Staff/Dashboard"), // Staff
                        2 => RedirectToPage("/Public/Index"), // Lecturer (Guest)
                        _ => RedirectToPage("/Public/Index")
                    };
                }
                else
                {
                    TempData["Error"] = response?.Message ?? "Login failed. Please check your credentials.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Login error: " + ex.Message;
            }

            return Page();
        }
    }
}
