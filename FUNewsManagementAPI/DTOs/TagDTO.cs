using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementAPI.DTOs
{
    public class TagDTO
    {
        public int TagId { get; set; }
        public string? TagName { get; set; }
        public string? Note { get; set; }
    }

    public class CreateTagDTO
    {
        [Required]
        [StringLength(50)]
        public string TagName { get; set; } = null!;

        [StringLength(400)]
        public string? Note { get; set; }
    }

    public class UpdateTagDTO
    {
        [StringLength(50)]
        public string? TagName { get; set; }

        [StringLength(400)]
        public string? Note { get; set; }
    }
}
