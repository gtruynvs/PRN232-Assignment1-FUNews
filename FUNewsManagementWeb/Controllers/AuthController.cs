using FUNewsManagementWeb.Models;
using FUNewsManagementWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagementWeb.Controllers
{
    public class AuthController : Controller
    {
        private readonly AccountService _accountService;

        public AuthController(AccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _accountService.LoginAsync(model);
                
                if (response?.Success == true && response.Account != null)
                {
                    // Store user session
                    var userSession = new UserSession
                    {
                        AccountId = response.Account.AccountId,
                        AccountName = response.Account.AccountName ?? "",
                        AccountEmail = response.Account.AccountEmail ?? "",
                        AccountRole = response.Account.AccountRole ?? 1,
                        RoleName = response.Account.RoleName ?? "User",
                        Token = response.Token ?? "",
                        IsAuthenticated = true
                    };

                    HttpContext.Session.SetString("UserSession", System.Text.Json.JsonSerializer.Serialize(userSession));
                    HttpContext.Session.SetString("Token", response.Token ?? "");

                    TempData["SuccessMessage"] = "Login successful!";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", response?.Message ?? "Invalid email or password");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "An error occurred during login. Please try again.");
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }

        private bool IsUserLoggedIn()
        {
            var userSessionJson = HttpContext.Session.GetString("UserSession");
            if (string.IsNullOrEmpty(userSessionJson))
                return false;

            try
            {
                var userSession = System.Text.Json.JsonSerializer.Deserialize<UserSession>(userSessionJson);
                return userSession?.IsAuthenticated == true;
            }
            catch
            {
                return false;
            }
        }

        private UserSession? GetCurrentUser()
        {
            var userSessionJson = HttpContext.Session.GetString("UserSession");
            if (string.IsNullOrEmpty(userSessionJson))
                return null;

            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<UserSession>(userSessionJson);
            }
            catch
            {
                return null;
            }
        }
    }
}
