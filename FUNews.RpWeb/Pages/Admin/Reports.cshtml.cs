using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Admin
{
    [CookieAuthentication(Roles = "Admin")]
    public class ReportsModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public ReportsModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TotalAllTime { get; set; }
        public int TotalInRange { get; set; }
        public int TotalToday { get; set; }
        public int TotalThisMonth { get; set; }

        public List<DailyCount> DailyCounts { get; set; } = new();

        public class DailyCount
        {
            public DateTime Date { get; set; }
            public int Count { get; set; }
        }

        public async Task OnGetAsync(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var allArticles = await _apiClient.GetNewsArticlesAsync(true);
                TotalAllTime = allArticles.Count;

                var today = DateTime.Today;
                TotalToday = allArticles.Count(a => a.CreatedDate.HasValue && a.CreatedDate.Value.Date == today);
                TotalThisMonth = allArticles.Count(a => a.CreatedDate.HasValue && a.CreatedDate.Value.Year == today.Year && a.CreatedDate.Value.Month == today.Month);

                StartDate = (startDate ?? today.AddDays(-6)).Date;
                EndDate = (endDate ?? today).Date;
                if (EndDate < StartDate)
                {
                    // Swap if provided in reverse
                    var tmp = StartDate;
                    StartDate = EndDate;
                    EndDate = tmp;
                }

                var rangeArticles = allArticles.Where(a => a.CreatedDate.HasValue && a.CreatedDate.Value.Date >= StartDate && a.CreatedDate.Value.Date <= EndDate).ToList();
                TotalInRange = rangeArticles.Count;

                // Seed all dates in range
                var cursor = StartDate;
                var map = new Dictionary<DateTime, int>();
                while (cursor <= EndDate)
                {
                    map[cursor] = 0;
                    cursor = cursor.AddDays(1);
                }
                foreach (var art in rangeArticles)
                {
                    var d = art.CreatedDate!.Value.Date;
                    map[d] = map[d] + 1;
                }

                DailyCounts = map.Select(kv => new DailyCount { Date = kv.Key, Count = kv.Value })
                                 .OrderBy(dc => dc.Date)
                                 .ToList();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading reports: " + ex.Message;
                StartDate = DateTime.Today.AddDays(-6);
                EndDate = DateTime.Today;
                DailyCounts = new List<DailyCount>();
            }
        }
    }
}


