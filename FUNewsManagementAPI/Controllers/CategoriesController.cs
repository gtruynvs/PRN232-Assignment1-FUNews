using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Services;
using FUNewsManagementAPI.DTOs;
using BusinessObjects;
using DataAccessObjects;

namespace FUNewsManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly FunewsManagementContext _context;

        public CategoriesController(ICategoryService categoryService, FunewsManagementContext context)
        {
            _categoryService = categoryService;
            _context = context;
        }

        /// <summary>
        /// Get all categories (OData enabled)
        /// </summary>
        [HttpGet]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public IQueryable<Category> GetCategories()
        {
            return _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.NewsArticles);
        }

        /// <summary>
        /// Get all categories (legacy DTO list)
        /// </summary>
        [HttpGet("legacy")]
        public ActionResult<IEnumerable<CategoryDTO>> GetCategoriesLegacy()
        {
            try
            {
                var categories = _categoryService.GetAll();
                var categoryDTOs = categories.Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    CategoryDesciption = c.CategoryDesciption,
                    ParentCategoryId = c.ParentCategoryId,
                    IsActive = c.IsActive,
                    ParentCategoryName = c.ParentCategory?.CategoryName
                }).ToList();

                return Ok(categoryDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get category by ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<CategoryDTO> GetCategory(short id)
        {
            try
            {
                var category = _categoryService.GetById(id);
                if (category == null)
                {
                    return NotFound(new { message = "Category not found" });
                }

                var categoryDTO = new CategoryDTO
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    CategoryDesciption = category.CategoryDesciption,
                    ParentCategoryId = category.ParentCategoryId,
                    IsActive = category.IsActive,
                    ParentCategoryName = category.ParentCategory?.CategoryName
                };

                return Ok(categoryDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new category
        /// </summary>
        [HttpPost]
        public ActionResult<CategoryDTO> CreateCategory([FromBody] CreateCategoryDTO createCategoryDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var category = new Category
                {
                    CategoryName = createCategoryDTO.CategoryName,
                    CategoryDesciption = createCategoryDTO.CategoryDesciption,
                    ParentCategoryId = createCategoryDTO.ParentCategoryId,
                    IsActive = createCategoryDTO.IsActive
                };

                _categoryService.Add(category);

                var categoryDTO = new CategoryDTO
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    CategoryDesciption = category.CategoryDesciption,
                    ParentCategoryId = category.ParentCategoryId,
                    IsActive = category.IsActive
                };

                return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryId }, categoryDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing category
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult UpdateCategory(short id, [FromBody] UpdateCategoryDTO updateCategoryDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingCategory = _categoryService.GetById(id);
                if (existingCategory == null)
                {
                    return NotFound(new { message = "Category not found" });
                }

                if (updateCategoryDTO.CategoryName != null)
                    existingCategory.CategoryName = updateCategoryDTO.CategoryName;
                if (updateCategoryDTO.CategoryDesciption != null)
                    existingCategory.CategoryDesciption = updateCategoryDTO.CategoryDesciption;
                if (updateCategoryDTO.ParentCategoryId.HasValue)
                    existingCategory.ParentCategoryId = updateCategoryDTO.ParentCategoryId;
                if (updateCategoryDTO.IsActive.HasValue)
                    existingCategory.IsActive = updateCategoryDTO.IsActive;

                _categoryService.Update(existingCategory);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a category
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(short id)
        {
            try
            {
                var category = _categoryService.GetById(id);
                if (category == null)
                {
                    return NotFound(new { message = "Category not found" });
                }

                _categoryService.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Search categories by name
        /// </summary>
        [HttpGet("search")]
        public ActionResult<IEnumerable<CategoryDTO>> SearchCategories([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    return BadRequest(new { message = "Search keyword is required" });
                }

                var categories = _categoryService.SearchByName(keyword);
                var categoryDTOs = categories.Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    CategoryDesciption = c.CategoryDesciption,
                    ParentCategoryId = c.ParentCategoryId,
                    IsActive = c.IsActive,
                    ParentCategoryName = c.ParentCategory?.CategoryName
                }).ToList();

                return Ok(categoryDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get child categories of a parent category
        /// </summary>
        [HttpGet("{id}/children")]
        public ActionResult<IEnumerable<CategoryDTO>> GetChildCategories(short id)
        {
            try
            {
                var children = _categoryService.GetChildren(id);
                var categoryDTOs = children.Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    CategoryDesciption = c.CategoryDesciption,
                    ParentCategoryId = c.ParentCategoryId,
                    IsActive = c.IsActive,
                    ParentCategoryName = c.ParentCategory?.CategoryName
                }).ToList();

                return Ok(categoryDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // Removed extra OData-prefixed endpoints and SingleResult; base GET already supports OData
    }
}
