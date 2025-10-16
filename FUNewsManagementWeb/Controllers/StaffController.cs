using FUNewsManagementWeb.Models;
using FUNewsManagementWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagementWeb.Controllers
{
    public class StaffController : Controller
    {
        private readonly NewsService _newsService;
        private readonly CategoryService _categoryService;
        private readonly TagService _tagService;
        private readonly AccountService _accountService;

        public StaffController(NewsService newsService, CategoryService categoryService, 
            TagService tagService, AccountService accountService)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _tagService = tagService;
            _accountService = accountService;
        }

        public async Task<IActionResult> Index()
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var user = GetCurrentUser();
            var myNews = await _newsService.GetNewsByAuthorAsync((short)user!.AccountId);
            var categories = await _categoryService.GetAllCategoriesAsync();

            ViewBag.MyNewsCount = myNews?.Count ?? 0;
            ViewBag.CategoriesCount = categories?.Count ?? 0;

            return View();
        }

        #region Category Management

        public async Task<IActionResult> Categories()
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories ?? new List<CategoryViewModel>());
        }

        public IActionResult CreateCategory()
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            return View(new CreateCategoryViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryViewModel model)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                var success = await _categoryService.CreateCategoryAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Category created successfully!";
                    return RedirectToAction("Categories");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create category. Please try again.");
                }
            }

            return View(model);
        }

        public async Task<IActionResult> EditCategory(short id)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new UpdateCategoryViewModel
            {
                CategoryName = category.CategoryName,
                CategoryDesciption = category.CategoryDesciption,
                ParentCategoryId = category.ParentCategoryId,
                IsActive = category.IsActive
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(short id, UpdateCategoryViewModel model)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                var success = await _categoryService.UpdateCategoryAsync(id, model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Category updated successfully!";
                    return RedirectToAction("Categories");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update category. Please try again.");
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(short id)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var success = await _categoryService.DeleteCategoryAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Category deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete category. It may be associated with news articles.";
            }

            return RedirectToAction("Categories");
        }

        #endregion

        #region News Management

        public async Task<IActionResult> News()
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var news = await _newsService.GetAllNewsAsync();
            return View(news ?? new List<NewsArticleViewModel>());
        }

        public async Task<IActionResult> CreateNews()
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var categories = await _categoryService.GetAllCategoriesAsync();
            var tags = await _tagService.GetAllTagsAsync();
            var user = GetCurrentUser();

            ViewBag.Categories = categories ?? new List<CategoryViewModel>();
            ViewBag.Tags = tags ?? new List<TagViewModel>();
            ViewBag.CreatedById = user?.AccountId;

            return View(new CreateNewsArticleViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> CreateNews(CreateNewsArticleViewModel model)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                var success = await _newsService.CreateNewsAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "News article created successfully!";
                    return RedirectToAction("News");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create news article. Please try again.");
                }
            }

            // Reload dropdown data
            var categories = await _categoryService.GetAllCategoriesAsync();
            var tags = await _tagService.GetAllTagsAsync();
            ViewBag.Categories = categories ?? new List<CategoryViewModel>();
            ViewBag.Tags = tags ?? new List<TagViewModel>();

            return View(model);
        }

        public async Task<IActionResult> EditNews(string id)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var news = await _newsService.GetNewsByIdAsync(id);
            if (news == null)
            {
                return NotFound();
            }

            var categories = await _categoryService.GetAllCategoriesAsync();
            var tags = await _tagService.GetAllTagsAsync();
            var user = GetCurrentUser();

            ViewBag.Categories = categories ?? new List<CategoryViewModel>();
            ViewBag.Tags = tags ?? new List<TagViewModel>();
            ViewBag.UpdatedById = user?.AccountId;

            var model = new UpdateNewsArticleViewModel
            {
                NewsTitle = news.NewsTitle,
                Headline = news.Headline,
                NewsContent = news.NewsContent,
                NewsSource = news.NewsSource,
                CategoryId = news.CategoryId,
                NewsStatus = news.NewsStatus,
                TagIds = news.Tags?.Select(t => t.TagId).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditNews(string id, UpdateNewsArticleViewModel model)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                var success = await _newsService.UpdateNewsAsync(id, model);
                if (success)
                {
                    TempData["SuccessMessage"] = "News article updated successfully!";
                    return RedirectToAction("News");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update news article. Please try again.");
                }
            }

            // Reload dropdown data
            var categories = await _categoryService.GetAllCategoriesAsync();
            var tags = await _tagService.GetAllTagsAsync();
            ViewBag.Categories = categories ?? new List<CategoryViewModel>();
            ViewBag.Tags = tags ?? new List<TagViewModel>();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteNews(string id)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var success = await _newsService.DeleteNewsAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "News article deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete news article. Please try again.";
            }

            return RedirectToAction("News");
        }

        public async Task<IActionResult> MyNews()
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var user = GetCurrentUser();
            var myNews = await _newsService.GetNewsByAuthorAsync((short)user!.AccountId);
            return View(myNews ?? new List<NewsArticleViewModel>());
        }

        #endregion

        #region Profile Management

        public async Task<IActionResult> Profile()
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            var user = GetCurrentUser();
            var account = await _accountService.GetAccountByIdAsync((short)user!.AccountId);
            
            if (account == null)
            {
                return NotFound();
            }

            var model = new ProfileViewModel
            {
                AccountId = account.AccountId,
                AccountName = account.AccountName ?? "",
                AccountEmail = account.AccountEmail ?? ""
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!IsStaff())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                var updateModel = new UpdateSystemAccountViewModel
                {
                    AccountName = model.AccountName,
                    AccountEmail = model.AccountEmail,
                    AccountPassword = model.NewPassword
                };

                var success = await _accountService.UpdateAccountAsync(model.AccountId, updateModel);
                if (success)
                {
                    TempData["SuccessMessage"] = "Profile updated successfully!";
                    return RedirectToAction("Profile");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update profile. Please try again.");
                }
            }

            return View(model);
        }

        #endregion

        private bool IsStaff()
        {
            var user = GetCurrentUser();
            return user?.AccountRole == 1; // Staff role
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
