using System.ComponentModel.DataAnnotations;

namespace FUNews.RpWeb.Models
{
    public class TagVM
    {
        public int TagId { get; set; }
        public string? TagName { get; set; }
        public string? Note { get; set; }
    }

    public class CreateTagDTO
    {
        [Required(ErrorMessage = "Tag Name is required")]
        [StringLength(50, ErrorMessage = "Tag Name cannot exceed 50 characters")]
        public string TagName { get; set; } = null!;

        [StringLength(400, ErrorMessage = "Note cannot exceed 400 characters")]
        public string? Note { get; set; }
    }

    public class UpdateTagDTO
    {
        [StringLength(50, ErrorMessage = "Tag Name cannot exceed 50 characters")]
        public string? TagName { get; set; }

        [StringLength(400, ErrorMessage = "Note cannot exceed 400 characters")]
        public string? Note { get; set; }
    }
}
