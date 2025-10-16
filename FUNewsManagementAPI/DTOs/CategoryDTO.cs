using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementAPI.DTOs
{
    public class CategoryDTO
    {
        public short CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategoryDesciption { get; set; } = null!;
        public short? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; }
        public string? ParentCategoryName { get; set; }
        public List<CategoryDTO>? Children { get; set; }
    }

    public class CreateCategoryDTO
    {
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = null!;

        [Required]
        [StringLength(250)]
        public string CategoryDesciption { get; set; } = null!;

        public short? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; } = true;
    }

    public class UpdateCategoryDTO
    {
        [StringLength(100)]
        public string? CategoryName { get; set; }

        [StringLength(250)]
        public string? CategoryDesciption { get; set; }

        public short? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; }
    }
}
