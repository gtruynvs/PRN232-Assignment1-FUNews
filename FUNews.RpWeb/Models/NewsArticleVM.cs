using System.ComponentModel.DataAnnotations;

namespace FUNews.RpWeb.Models
{
    public class NewsArticleVM
    {
        public string NewsArticleId { get; set; } = null!;
        public string? NewsTitle { get; set; }
        public string Headline { get; set; } = null!;
        public DateTime? CreatedDate { get; set; }
        public string? NewsContent { get; set; }
        public string? NewsSource { get; set; }
        public short? CategoryId { get; set; }
        public bool? NewsStatus { get; set; }
        public short? CreatedById { get; set; }
        public short? UpdatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? CategoryName { get; set; }
        public string? CreatedByName { get; set; }
        public List<TagVM>? Tags { get; set; }
    }

    public class CreateNewsDTO
    {
        [Required(ErrorMessage = "News Article ID is required")]
        [StringLength(20, ErrorMessage = "News Article ID cannot exceed 20 characters")]
        public string NewsArticleId { get; set; } = null!;

        [StringLength(400, ErrorMessage = "News Title cannot exceed 400 characters")]
        public string? NewsTitle { get; set; }

        [Required(ErrorMessage = "Headline is required")]
        [StringLength(150, ErrorMessage = "Headline cannot exceed 150 characters")]
        public string Headline { get; set; } = null!;

        [StringLength(4000, ErrorMessage = "News Content cannot exceed 4000 characters")]
        public string? NewsContent { get; set; }

        [StringLength(400, ErrorMessage = "News Source cannot exceed 400 characters")]
        public string? NewsSource { get; set; }

        public short? CategoryId { get; set; }
        public bool? NewsStatus { get; set; } = true;
        public short? CreatedById { get; set; }
        public List<int>? TagIds { get; set; }
    }

    public class UpdateNewsDTO
    {
        public string NewsArticleId { get; set; } = null!;

        [StringLength(400, ErrorMessage = "News Title cannot exceed 400 characters")]
        public string? NewsTitle { get; set; }

        [StringLength(150, ErrorMessage = "Headline cannot exceed 150 characters")]
        public string? Headline { get; set; }

        [StringLength(4000, ErrorMessage = "News Content cannot exceed 4000 characters")]
        public string? NewsContent { get; set; }

        [StringLength(400, ErrorMessage = "News Source cannot exceed 400 characters")]
        public string? NewsSource { get; set; }

        public short? CategoryId { get; set; }
        public bool? NewsStatus { get; set; }
        public short? UpdatedById { get; set; }
        public List<int>? TagIds { get; set; }
    }
}
