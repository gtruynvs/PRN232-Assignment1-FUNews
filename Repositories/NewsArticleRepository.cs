using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class NewsArticleRepository : INewsArticleRepository
    {
        private readonly NewsArticleDAO _dao;

        public NewsArticleRepository(NewsArticleDAO dao)
        {
            _dao = dao;
        }

        public void Add(NewsArticle article) => _dao.AddNewsArticle(article);

        public void Delete(string id) => _dao.DeleteNewsArticle(id);

        public List<NewsArticle> GetActiveNews() => _dao.GetActiveNews();

        public List<NewsArticle> GetAll(bool includeInactive = false) => _dao.GetAllNewsArticles(includeInactive);

        public NewsArticle? GetById(string id) => _dao.GetNewsById(id);

        public List<NewsArticle> GetByAuthor(short authorId) => _dao.GetByAuthorId(authorId);

        public List<NewsArticle> GetByDateRange(DateTime start, DateTime end) => _dao.GetByDateRange(start, end);

        public List<NewsArticle> SearchByTitle(string keyword) => _dao.SearchByTitle(keyword);

        public void Update(NewsArticle article) => _dao.UpdateNewsArticle(article);

        public async Task<IEnumerable<NewsArticle>> SearchAsync(string keyword)
        {
            return await _dao.SearchAsync(keyword);
        }
    }
}
