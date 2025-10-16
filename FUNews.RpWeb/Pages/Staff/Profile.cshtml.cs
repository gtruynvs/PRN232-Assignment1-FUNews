using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Staff
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class ProfileModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly CookieAuthenticationService _cookieAuth;

        public ProfileModel(ApiClient apiClient, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _cookieAuth = cookieAuth;
        }

        [BindProperty]
        public UpdateSystemAccountDTO UpdateAccountDTO { get; set; } = new();
        [BindProperty]
        public short AccountId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Get current user ID from cookie
                var userId = _cookieAuth.GetUserId(HttpContext);
                if (string.IsNullOrEmpty(userId) || !short.TryParse(userId, out short userIdShort))
                {
                    TempData["Error"] = "Unable to identify current user.";
                    return RedirectToPage("/Staff/Dashboard");
                }

                // Load current user's account
                var account = await _apiClient.GetSystemAccountAsync(userIdShort);
                if (account == null)
                {
                    TempData["Error"] = "Account not found.";
                    return RedirectToPage("/Staff/Dashboard");
                }

                // Populate the form with current data
                AccountId = account.AccountId;
                UpdateAccountDTO.AccountName = account.AccountName;
                UpdateAccountDTO.AccountEmail = account.AccountEmail;
                UpdateAccountDTO.AccountRole = account.AccountRole;
                // Password is not populated for security reasons
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading profile: " + ex.Message;
                return RedirectToPage("/Staff/Dashboard");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // Verify this is the current user's account
                var userId = _cookieAuth.GetUserId(HttpContext);
                if (string.IsNullOrEmpty(userId) || !short.TryParse(userId, out short userIdShort))
                {
                    TempData["Error"] = "Unable to identify current user.";
                    return RedirectToPage("/Staff/Dashboard");
                }

                if (AccountId != userIdShort)
                {
                    TempData["Error"] = "You can only edit your own profile.";
                    return RedirectToPage("/Staff/Dashboard");
                }

                // Preserve current role; do not force change

                if (ModelState.IsValid)
                {
                    var success = await _apiClient.UpdateSystemAccountAsync(AccountId, UpdateAccountDTO);

                    if (success)
                    {
                        TempData["Success"] = "Profile updated successfully!";
                        return RedirectToPage("/Staff/Dashboard");
                    }
                    else
                    {
                        TempData["Error"] = "Failed to update profile. Please try again.";
                    }
                }
                else
                {
                    TempData["Error"] = "Please correct the errors below.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating profile: " + ex.Message;
            }

            return Page();
        }
    }
}
