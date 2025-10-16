using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementWeb.Models
{
    public class NewsArticleViewModel
    {
        public string NewsArticleId { get; set; } = string.Empty;
        public string? NewsTitle { get; set; }
        public string Headline { get; set; } = string.Empty;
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
        public List<TagViewModel>? Tags { get; set; }
    }

    public class CreateNewsArticleViewModel
    {
        [Required(ErrorMessage = "News Article ID is required")]
        [StringLength(20, ErrorMessage = "News Article ID cannot exceed 20 characters")]
        public string NewsArticleId { get; set; } = string.Empty;

        [StringLength(400, ErrorMessage = "News Title cannot exceed 400 characters")]
        public string? NewsTitle { get; set; }

        [Required(ErrorMessage = "Headline is required")]
        [StringLength(150, ErrorMessage = "Headline cannot exceed 150 characters")]
        public string Headline { get; set; } = string.Empty;

        [StringLength(4000, ErrorMessage = "News Content cannot exceed 4000 characters")]
        public string? NewsContent { get; set; }

        [StringLength(400, ErrorMessage = "News Source cannot exceed 400 characters")]
        public string? NewsSource { get; set; }

        public short? CategoryId { get; set; }
        public bool? NewsStatus { get; set; } = true;
        public short? CreatedById { get; set; }
        public List<int>? TagIds { get; set; }
    }

    public class UpdateNewsArticleViewModel
    {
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
