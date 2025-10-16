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
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;
        private readonly FunewsManagementContext _context;

        public TagsController(ITagService tagService, FunewsManagementContext context)
        {
            _tagService = tagService;
            _context = context;
        }

        /// <summary>
        /// Get all tags (OData enabled)
        /// </summary>
        [HttpGet]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public IQueryable<Tag> GetTags()
        {
            return _context.Tags
                .Include(t => t.NewsArticles);
        }

        /// <summary>
        /// Get all tags (legacy DTO list)
        /// </summary>
        [HttpGet("legacy")]
        public ActionResult<IEnumerable<TagDTO>> GetTagsLegacy()
        {
            try
            {
                var tags = _tagService.GetAll();
                var tagDTOs = tags.Select(t => new TagDTO
                {
                    TagId = t.TagId,
                    TagName = t.TagName,
                    Note = t.Note
                }).ToList();

                return Ok(tagDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get tag by ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<TagDTO> GetTag(int id)
        {
            try
            {
                var tag = _tagService.GetById(id);
                if (tag == null)
                {
                    return NotFound(new { message = "Tag not found" });
                }

                var tagDTO = new TagDTO
                {
                    TagId = tag.TagId,
                    TagName = tag.TagName,
                    Note = tag.Note
                };

                return Ok(tagDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new tag
        /// </summary>
        [HttpPost]
        public ActionResult<TagDTO> CreateTag([FromBody] CreateTagDTO createTagDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var tag = new Tag
                {
                    TagName = createTagDTO.TagName,
                    Note = createTagDTO.Note
                };

                _tagService.Add(tag);

                var tagDTO = new TagDTO
                {
                    TagId = tag.TagId,
                    TagName = tag.TagName,
                    Note = tag.Note
                };

                return CreatedAtAction(nameof(GetTag), new { id = tag.TagId }, tagDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing tag
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult UpdateTag(int id, [FromBody] UpdateTagDTO updateTagDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingTag = _tagService.GetById(id);
                if (existingTag == null)
                {
                    return NotFound(new { message = "Tag not found" });
                }

                if (updateTagDTO.TagName != null)
                    existingTag.TagName = updateTagDTO.TagName;
                if (updateTagDTO.Note != null)
                    existingTag.Note = updateTagDTO.Note;

                _tagService.Update(existingTag);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a tag
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult DeleteTag(int id)
        {
            try
            {
                var tag = _tagService.GetById(id);
                if (tag == null)
                {
                    return NotFound(new { message = "Tag not found" });
                }

                _tagService.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Search tags by name
        /// </summary>
        [HttpGet("search")]
        public ActionResult<IEnumerable<TagDTO>> SearchTags([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    return BadRequest(new { message = "Search keyword is required" });
                }

                var tags = _tagService.SearchByName(keyword);
                var tagDTOs = tags.Select(t => new TagDTO
                {
                    TagId = t.TagId,
                    TagName = t.TagName,
                    Note = t.Note
                }).ToList();

                return Ok(tagDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // OData-specific endpoints
        /// <summary>
        /// OData endpoint for querying tags with advanced filtering, sorting, and paging
        /// </summary>
        // Removed extra OData endpoints; base [HttpGet] already supports OData

        /// <summary>
        /// OData endpoint for getting a single tag by key
        /// </summary>
        // Removed SingleResult OData-by-key endpoint to avoid dependency on OData.Results
    }
}
