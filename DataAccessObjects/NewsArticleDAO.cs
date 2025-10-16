using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class NewsArticleDAO
    {

        private readonly FunewsManagementContext _context;

        public NewsArticleDAO(FunewsManagementContext context)
        {
            _context = context;
        }

        public List<NewsArticle> GetAllNewsArticles(bool includeInactive = false)
        {
            IQueryable<NewsArticle> query = _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags);

            if (!includeInactive)
            {
                query = query.Where(n => n.NewsStatus == true);
            }

            return query.ToList();
        }

        public NewsArticle? GetNewsById(string newsId)
        {
            return _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .FirstOrDefault(n => n.NewsArticleId == newsId);
        }

        public void AddNewsArticle(NewsArticle article)
        {
            _context.NewsArticles.Add(article);
            _context.SaveChanges();
        }

        public  void UpdateNewsArticle(NewsArticle article)
        {
            
            _context.NewsArticles.Update(article);
            _context.SaveChanges();
        }

        public  void DeleteNewsArticle(string newsId)
        {
            
            var article = _context.NewsArticles
                .Include(n => n.Tags)
                .FirstOrDefault(n => n.NewsArticleId == newsId);

            if (article == null)
                throw new Exception("News article not found.");

            // Detach tags from the article (do not delete Tag entities)
            if (article.Tags != null && article.Tags.Any())
            {
                article.Tags.Clear();
            }

            _context.NewsArticles.Remove(article);
            _context.SaveChanges();
        }

        public  List<NewsArticle> SearchByTitle(string keyword)
        {
            
            return _context.NewsArticles
                .Where(n => n.NewsTitle!.Contains(keyword))
                .Include(n => n.Category)
                .Include(n => n.Tags)
                .ToList();
        }

        public  List<NewsArticle> GetByAuthorId(short authorId)
        {
            
            return _context.NewsArticles
                .Where(n => n.CreatedById == authorId)
                .Include(n => n.Category)
                .ToList();
        }

        public  List<NewsArticle> GetByDateRange(DateTime start, DateTime end)
        {
            
            return _context.NewsArticles
                .Where(n => n.CreatedDate >= start && n.CreatedDate <= end)
                .Include(n => n.Category)
                .ToList();
        }

        public  List<NewsArticle> GetActiveNews()
        {
            
            return _context.NewsArticles
                .Where(n => n.NewsStatus == true)
                .Include(n => n.Category)
                .ToList();
        }

        public async Task<IEnumerable<NewsArticle>> SearchAsync(string keyword)
        {
            return await _context.NewsArticles
                .Where(n => n.Headline.Contains(keyword) || (n.NewsContent != null && n.NewsContent.Contains(keyword)))
                .ToListAsync();
        }
    }
}
