using System.ComponentModel.DataAnnotations;

namespace FUNews.RpWeb.Models
{
    public class CategoryVM
    {
        public short CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategoryDesciption { get; set; } = null!;
        public short? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; }
        public string? ParentCategoryName { get; set; }
        public List<CategoryVM>? Children { get; set; }
    }

    public class CreateCategoryDTO
    {
        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(100, ErrorMessage = "Category Name cannot exceed 100 characters")]
        public string CategoryName { get; set; } = null!;

        [Required(ErrorMessage = "Category Description is required")]
        [StringLength(250, ErrorMessage = "Category Description cannot exceed 250 characters")]
        public string CategoryDesciption { get; set; } = null!;

        public short? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; } = true;
    }

    public class UpdateCategoryDTO
    {
        [StringLength(100, ErrorMessage = "Category Name cannot exceed 100 characters")]
        public string? CategoryName { get; set; }

        [StringLength(250, ErrorMessage = "Category Description cannot exceed 250 characters")]
        public string? CategoryDesciption { get; set; }

        public short? ParentCategoryId { get; set; }
        public bool IsActive { get; set; }
    }
}
