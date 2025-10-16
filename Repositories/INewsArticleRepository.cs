using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public interface INewsArticleRepository
    {
        List<NewsArticle> GetAll(bool includeInactive = false);
        NewsArticle? GetById(string id);
        void Add(NewsArticle article);
        void Update(NewsArticle article);
        void Delete(string id);
        List<NewsArticle> SearchByTitle(string keyword);
        List<NewsArticle> GetByAuthor(short authorId);
        List<NewsArticle> GetByDateRange(DateTime start, DateTime end);
        List<NewsArticle> GetActiveNews();
        Task<IEnumerable<NewsArticle>> SearchAsync(string keyword);

    }
}
