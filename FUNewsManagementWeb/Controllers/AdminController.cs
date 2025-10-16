using FUNewsManagementWeb.Models;
using FUNewsManagementWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagementWeb.Controllers
{
    public class AdminController : Controller
    {
        private readonly AccountService _accountService;
        private readonly NewsService _newsService;

        public AdminController(AccountService accountService, NewsService newsService)
        {
            _accountService = accountService;
            _newsService = newsService;
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Auth");
            }

            // Get statistics for dashboard
            var accounts = await _accountService.GetAllAccountsAsync();
            var news = await _newsService.GetAllNewsAsync();

            ViewBag.TotalAccounts = accounts?.Count ?? 0;
            ViewBag.TotalNews = news?.Count ?? 0;
            ViewBag.ActiveNews = news?.Count(n => n.NewsStatus == true) ?? 0;

            return View();
        }

        #region Account Management

        public async Task<IActionResult> Accounts()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Auth");
            }

            var accounts = await _accountService.GetAllAccountsAsync();
            return View(accounts ?? new List<SystemAccountViewModel>());
        }

        public IActionResult CreateAccount()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Auth");
            }

            return View(new CreateSystemAccountViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount(CreateSystemAccountViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                var success = await _accountService.CreateAccountAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Account created successfully!";
                    return RedirectToAction("Accounts");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create account. Please try again.");
                }
            }

            return View(model);
        }

        public async Task<IActionResult> EditAccount(short id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Auth");
            }

            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
            {
                return NotFound();
            }

            var model = new UpdateSystemAccountViewModel
            {
                AccountName = account.AccountName,
                AccountEmail = account.AccountEmail,
                AccountRole = account.AccountRole
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditAccount(short id, UpdateSystemAccountViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                var success = await _accountService.UpdateAccountAsync(id, model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Account updated successfully!";
                    return RedirectToAction("Accounts");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update account. Please try again.");
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAccount(short id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Auth");
            }

            var success = await _accountService.DeleteAccountAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Account deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete account. It may be associated with news articles.";
            }

            return RedirectToAction("Accounts");
        }

        #endregion

        #region Reports

        public async Task<IActionResult> Reports(DateTime? startDate, DateTime? endDate)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (startDate.HasValue && endDate.HasValue)
            {
                var news = await _newsService.GetNewsByDateRangeAsync(startDate.Value, endDate.Value);
                var sortedNews = news?.OrderByDescending(n => n.CreatedDate).ToList() ?? new List<NewsArticleViewModel>();
                
                ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
                ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
                ViewBag.ReportData = sortedNews;
            }

            return View();
        }

        #endregion

        private bool IsAdmin()
        {
            var user = GetCurrentUser();
            return user?.AccountRole == 0; // Admin role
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
