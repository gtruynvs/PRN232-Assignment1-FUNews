using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.SystemAccounts
{
    [CookieAuthentication(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public CreateModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [BindProperty]
        public CreateSystemAccountDTO CreateAccountDTO { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            // Set default values
            CreateAccountDTO.AccountRole = 1; // Default to Staff
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var createdAccount = await _apiClient.CreateSystemAccountAsync(CreateAccountDTO);

                    if (createdAccount != null)
                    {
                        TempData["Success"] = "System account created successfully!";
                        return RedirectToPage("Index");
                    }
                    else
                    {
                        TempData["Error"] = "Failed to create system account. Please try again.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error creating system account: " + ex.Message;
                }
            }

            return Page();
        }
    }
}
