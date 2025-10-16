using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementAPI.DTOs
{
    public class NewsArticleDTO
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
        public List<TagDTO>? Tags { get; set; }
    }

    public class CreateNewsArticleDTO
    {
        [Required]
        [StringLength(20)]
        public string NewsArticleId { get; set; } = null!;

        [StringLength(400)]
        public string? NewsTitle { get; set; }

        [Required]
        [StringLength(150)]
        public string Headline { get; set; } = null!;

        [StringLength(4000)]
        public string? NewsContent { get; set; }

        [StringLength(400)]
        public string? NewsSource { get; set; }

        public short? CategoryId { get; set; }
        public bool? NewsStatus { get; set; }
        public short? CreatedById { get; set; }
        public List<int>? TagIds { get; set; }
    }

    public class UpdateNewsArticleDTO
    {
        [StringLength(400)]
        public string? NewsTitle { get; set; }

        [StringLength(150)]
        public string? Headline { get; set; }

        [StringLength(4000)]
        public string? NewsContent { get; set; }

        [StringLength(400)]
        public string? NewsSource { get; set; }

        public short? CategoryId { get; set; }
        public bool? NewsStatus { get; set; }
        public short? UpdatedById { get; set; }
        public List<int>? TagIds { get; set; }
    }
}
