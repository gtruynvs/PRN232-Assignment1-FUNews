using FUNewsManagementWeb.Models;
using FUNewsManagementWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagementWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly NewsService _newsService;

        public HomeController(NewsService newsService)
        {
            _newsService = newsService;
        }

        public async Task<IActionResult> Index()
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                // Public view - show only active news
                var activeNews = await _newsService.GetActiveNewsAsync();
                return View("PublicIndex", activeNews ?? new List<NewsArticleViewModel>());
            }

            // Authenticated user - show dashboard based on role
            if (user.AccountRole == 0) // Admin
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (user.AccountRole == 1) // Staff
            {
                return RedirectToAction("Index", "Staff");
            }

            // Default to public view
            var news = await _newsService.GetActiveNewsAsync();
            return View("PublicIndex", news ?? new List<NewsArticleViewModel>());
        }

        public async Task<IActionResult> NewsDetails(string id)
        {
            var news = await _newsService.GetNewsByIdAsync(id);
            if (news == null)
            {
                return NotFound();
            }
            return View(news);
        }

        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return RedirectToAction("Index");
            }

            var results = await _newsService.SearchNewsAsync(keyword);
            ViewBag.SearchKeyword = keyword;
            return View("PublicIndex", results ?? new List<NewsArticleViewModel>());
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