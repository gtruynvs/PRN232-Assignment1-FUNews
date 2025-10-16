using BusinessObjects;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class NewsArticleService : INewsArticleService
    {
        private readonly INewsArticleRepository _repo;

        public NewsArticleService(INewsArticleRepository repo)
        {
            _repo = repo;
        }

        public void Add(NewsArticle article) => _repo.Add(article);
        public void Delete(string id) => _repo.Delete(id);
        public List<NewsArticle> GetActiveNews() => _repo.GetActiveNews();
        public List<NewsArticle> GetAll(bool includeInactive = false) => _repo.GetAll(includeInactive);
        public NewsArticle? GetById(string id) => _repo.GetById(id);
        public List<NewsArticle> GetByAuthor(short authorId) => _repo.GetByAuthor(authorId);
        public List<NewsArticle> GetByDateRange(DateTime start, DateTime end) => _repo.GetByDateRange(start, end);
        public List<NewsArticle> SearchByTitle(string keyword) => _repo.SearchByTitle(keyword);
        public void Update(NewsArticle article) => _repo.Update(article);

        public async Task<IEnumerable<NewsArticle>> SearchAsync(string keyword)
        {
            var list = _repo.GetAll();

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list
                    .Where(a =>
                        (!string.IsNullOrEmpty(a.NewsContent) && a.NewsContent.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(a.NewsTitle) && a.NewsTitle.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    )
                    .ToList();
            }

            return await Task.FromResult(list);
        }


    }
}
