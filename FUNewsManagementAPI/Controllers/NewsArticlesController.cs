using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using Services;
using FUNewsManagementAPI.DTOs;
using BusinessObjects;
using DataAccessObjects;

namespace FUNewsManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsArticlesController : ControllerBase
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly FunewsManagementContext _context;

        public NewsArticlesController(INewsArticleService newsArticleService, ICategoryService categoryService, ITagService tagService, FunewsManagementContext context)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
            _tagService = tagService;
            _context = context;
        }

        /// <summary>
        /// Get all news articles (OData enabled)
        /// </summary>
        [HttpGet]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public IQueryable<NewsArticle> GetNewsArticles()
        {
            return _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags);
        }

        /// <summary>
        /// Get all news articles (legacy DTO list)
        /// </summary>
        [HttpGet("legacy")]
        public ActionResult<IEnumerable<NewsArticleDTO>> GetNewsArticlesLegacy([FromQuery] bool includeInactive = false)
        {
            try
            {
                var articles = _newsArticleService.GetAll(includeInactive);
                var articleDTOs = articles.Select(a => new NewsArticleDTO
                {
                    NewsArticleId = a.NewsArticleId,
                    NewsTitle = a.NewsTitle,
                    Headline = a.Headline,
                    CreatedDate = a.CreatedDate,
                    NewsContent = a.NewsContent,
                    NewsSource = a.NewsSource,
                    CategoryId = a.CategoryId,
                    NewsStatus = a.NewsStatus,
                    CreatedById = a.CreatedById,
                    UpdatedById = a.UpdatedById,
                    ModifiedDate = a.ModifiedDate,
                    CategoryName = a.Category?.CategoryName,
                    CreatedByName = a.CreatedBy?.AccountName,
                    Tags = a.Tags?.Select(t => new TagDTO
                    {
                        TagId = t.TagId,
                        TagName = t.TagName,
                        Note = t.Note
                    }).ToList()
                }).ToList();

                return Ok(articleDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get news article by ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<NewsArticleDTO> GetNewsArticle(string id)
        {
            try
            {
                var article = _newsArticleService.GetById(id);
                if (article == null)
                {
                    return NotFound(new { message = "News article not found" });
                }

                var articleDTO = new NewsArticleDTO
                {
                    NewsArticleId = article.NewsArticleId,
                    NewsTitle = article.NewsTitle,
                    Headline = article.Headline,
                    CreatedDate = article.CreatedDate,
                    NewsContent = article.NewsContent,
                    NewsSource = article.NewsSource,
                    CategoryId = article.CategoryId,
                    NewsStatus = article.NewsStatus,
                    CreatedById = article.CreatedById,
                    UpdatedById = article.UpdatedById,
                    ModifiedDate = article.ModifiedDate,
                    CategoryName = article.Category?.CategoryName,
                    CreatedByName = article.CreatedBy?.AccountName,
                    Tags = article.Tags?.Select(t => new TagDTO
                    {
                        TagId = t.TagId,
                        TagName = t.TagName,
                        Note = t.Note
                    }).ToList()
                };

                return Ok(articleDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new news article
        /// </summary>
        [HttpPost]
        public ActionResult<NewsArticleDTO> CreateNewsArticle([FromBody] CreateNewsArticleDTO createArticleDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var article = new NewsArticle
                {
                    NewsArticleId = createArticleDTO.NewsArticleId,
                    NewsTitle = createArticleDTO.NewsTitle,
                    Headline = createArticleDTO.Headline,
                    NewsContent = createArticleDTO.NewsContent,
                    NewsSource = createArticleDTO.NewsSource,
                    CategoryId = createArticleDTO.CategoryId,
                    NewsStatus = createArticleDTO.NewsStatus ?? true,
                    CreatedById = createArticleDTO.CreatedById,
                    CreatedDate = DateTime.Now
                };

                // Add tags if provided
                if (createArticleDTO.TagIds != null && createArticleDTO.TagIds.Any())
                {
                    var tags = _tagService.GetAll().Where(t => createArticleDTO.TagIds.Contains(t.TagId)).ToList();
                    article.Tags = tags;
                }

                _newsArticleService.Add(article);

                var articleDTO = new NewsArticleDTO
                {
                    NewsArticleId = article.NewsArticleId,
                    NewsTitle = article.NewsTitle,
                    Headline = article.Headline,
                    CreatedDate = article.CreatedDate,
                    NewsContent = article.NewsContent,
                    NewsSource = article.NewsSource,
                    CategoryId = article.CategoryId,
                    NewsStatus = article.NewsStatus,
                    CreatedById = article.CreatedById,
                    CategoryName = article.Category?.CategoryName,
                    CreatedByName = article.CreatedBy?.AccountName,
                    Tags = article.Tags?.Select(t => new TagDTO
                    {
                        TagId = t.TagId,
                        TagName = t.TagName,
                        Note = t.Note
                    }).ToList()
                };

                return CreatedAtAction(nameof(GetNewsArticle), new { id = article.NewsArticleId }, articleDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing news article
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult UpdateNewsArticle(string id, [FromBody] UpdateNewsArticleDTO updateArticleDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingArticle = _newsArticleService.GetById(id);
                if (existingArticle == null)
                {
                    return NotFound(new { message = "News article not found" });
                }

                if (updateArticleDTO.NewsTitle != null)
                    existingArticle.NewsTitle = updateArticleDTO.NewsTitle;
                if (updateArticleDTO.Headline != null)
                    existingArticle.Headline = updateArticleDTO.Headline;
                if (updateArticleDTO.NewsContent != null)
                    existingArticle.NewsContent = updateArticleDTO.NewsContent;
                if (updateArticleDTO.NewsSource != null)
                    existingArticle.NewsSource = updateArticleDTO.NewsSource;
                if (updateArticleDTO.CategoryId.HasValue)
                    existingArticle.CategoryId = updateArticleDTO.CategoryId;
                if (updateArticleDTO.NewsStatus.HasValue)
                    existingArticle.NewsStatus = updateArticleDTO.NewsStatus;
                if (updateArticleDTO.UpdatedById.HasValue)
                    existingArticle.UpdatedById = updateArticleDTO.UpdatedById;

                existingArticle.ModifiedDate = DateTime.Now;

                // Update tags if provided
                if (updateArticleDTO.TagIds != null)
                {
                    var tags = _tagService.GetAll().Where(t => updateArticleDTO.TagIds.Contains(t.TagId)).ToList();
                    existingArticle.Tags = tags;
                }

                _newsArticleService.Update(existingArticle);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a news article
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult DeleteNewsArticle(string id)
        {
            try
            {
                var article = _newsArticleService.GetById(id);
                if (article == null)
                {
                    return NotFound(new { message = "News article not found" });
                }

                _newsArticleService.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Search news articles by title
        /// </summary>
        [HttpGet("search")]
        public ActionResult<IEnumerable<NewsArticleDTO>> SearchNewsArticles([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    return BadRequest(new { message = "Search keyword is required" });
                }

                var articles = _newsArticleService.SearchByTitle(keyword);
                var articleDTOs = articles.Select(a => new NewsArticleDTO
                {
                    NewsArticleId = a.NewsArticleId,
                    NewsTitle = a.NewsTitle,
                    Headline = a.Headline,
                    CreatedDate = a.CreatedDate,
                    NewsContent = a.NewsContent,
                    NewsSource = a.NewsSource,
                    CategoryId = a.CategoryId,
                    NewsStatus = a.NewsStatus,
                    CreatedById = a.CreatedById,
                    UpdatedById = a.UpdatedById,
                    ModifiedDate = a.ModifiedDate,
                    CategoryName = a.Category?.CategoryName,
                    CreatedByName = a.CreatedBy?.AccountName,
                    Tags = a.Tags?.Select(t => new TagDTO
                    {
                        TagId = t.TagId,
                        TagName = t.TagName,
                        Note = t.Note
                    }).ToList()
                }).ToList();

                return Ok(articleDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get news articles by author
        /// </summary>
        [HttpGet("author/{authorId}")]
        public ActionResult<IEnumerable<NewsArticleDTO>> GetNewsArticlesByAuthor(short authorId)
        {
            try
            {
                var articles = _newsArticleService.GetByAuthor(authorId);
                var articleDTOs = articles.Select(a => new NewsArticleDTO
                {
                    NewsArticleId = a.NewsArticleId,
                    NewsTitle = a.NewsTitle,
                    Headline = a.Headline,
                    CreatedDate = a.CreatedDate,
                    NewsContent = a.NewsContent,
                    NewsSource = a.NewsSource,
                    CategoryId = a.CategoryId,
                    NewsStatus = a.NewsStatus,
                    CreatedById = a.CreatedById,
                    UpdatedById = a.UpdatedById,
                    ModifiedDate = a.ModifiedDate,
                    CategoryName = a.Category?.CategoryName,
                    CreatedByName = a.CreatedBy?.AccountName,
                    Tags = a.Tags?.Select(t => new TagDTO
                    {
                        TagId = t.TagId,
                        TagName = t.TagName,
                        Note = t.Note
                    }).ToList()
                }).ToList();

                return Ok(articleDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get news articles by date range
        /// </summary>
        [HttpGet("date-range")]
        public ActionResult<IEnumerable<NewsArticleDTO>> GetNewsArticlesByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var articles = _newsArticleService.GetByDateRange(startDate, endDate);
                var articleDTOs = articles.Select(a => new NewsArticleDTO
                {
                    NewsArticleId = a.NewsArticleId,
                    NewsTitle = a.NewsTitle,
                    Headline = a.Headline,
                    CreatedDate = a.CreatedDate,
                    NewsContent = a.NewsContent,
                    NewsSource = a.NewsSource,
                    CategoryId = a.CategoryId,
                    NewsStatus = a.NewsStatus,
                    CreatedById = a.CreatedById,
                    UpdatedById = a.UpdatedById,
                    ModifiedDate = a.ModifiedDate,
                    CategoryName = a.Category?.CategoryName,
                    CreatedByName = a.CreatedBy?.AccountName,
                    Tags = a.Tags?.Select(t => new TagDTO
                    {
                        TagId = t.TagId,
                        TagName = t.TagName,
                        Note = t.Note
                    }).ToList()
                }).ToList();

                return Ok(articleDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get active news articles only
        /// </summary>
        [HttpGet("active")]
        public ActionResult<IEnumerable<NewsArticleDTO>> GetActiveNewsArticles()
        {
            try
            {
                var articles = _newsArticleService.GetActiveNews();
                var articleDTOs = articles.Select(a => new NewsArticleDTO
                {
                    NewsArticleId = a.NewsArticleId,
                    NewsTitle = a.NewsTitle,
                    Headline = a.Headline,
                    CreatedDate = a.CreatedDate,
                    NewsContent = a.NewsContent,
                    NewsSource = a.NewsSource,
                    CategoryId = a.CategoryId,
                    NewsStatus = a.NewsStatus,
                    CreatedById = a.CreatedById,
                    UpdatedById = a.UpdatedById,
                    ModifiedDate = a.ModifiedDate,
                    CategoryName = a.Category?.CategoryName,
                    CreatedByName = a.CreatedBy?.AccountName,
                    Tags = a.Tags?.Select(t => new TagDTO
                    {
                        TagId = t.TagId,
                        TagName = t.TagName,
                        Note = t.Note
                    }).ToList()
                }).ToList();

                return Ok(articleDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // Removed extra OData-prefixed endpoints and SingleResult; base GET already supports OData
    }
}
