using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementWeb.Models
{
    public class TagViewModel
    {
        public int TagId { get; set; }
        public string? TagName { get; set; }
        public string? Note { get; set; }
    }

    public class CreateTagViewModel
    {
        [Required(ErrorMessage = "Tag Name is required")]
        [StringLength(50, ErrorMessage = "Tag Name cannot exceed 50 characters")]
        public string TagName { get; set; } = string.Empty;

        [StringLength(400, ErrorMessage = "Note cannot exceed 400 characters")]
        public string? Note { get; set; }
    }

    public class UpdateTagViewModel
    {
        [StringLength(50, ErrorMessage = "Tag Name cannot exceed 50 characters")]
        public string? TagName { get; set; }

        [StringLength(400, ErrorMessage = "Note cannot exceed 400 characters")]
        public string? Note { get; set; }
    }
}
