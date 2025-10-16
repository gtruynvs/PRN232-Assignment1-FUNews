using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementWeb.Models
{
    public class CategoryViewModel
    {
        public short CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryDesciption { get; set; } = string.Empty;
        public short? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; }
        public string? ParentCategoryName { get; set; }
        public List<CategoryViewModel>? Children { get; set; }
    }

    public class CreateCategoryViewModel
    {
        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(100, ErrorMessage = "Category Name cannot exceed 100 characters")]
        public string CategoryName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category Description is required")]
        [StringLength(250, ErrorMessage = "Category Description cannot exceed 250 characters")]
        public string CategoryDesciption { get; set; } = string.Empty;

        public short? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; } = true;
    }

    public class UpdateCategoryViewModel
    {
        [StringLength(100, ErrorMessage = "Category Name cannot exceed 100 characters")]
        public string? CategoryName { get; set; }

        [StringLength(250, ErrorMessage = "Category Description cannot exceed 250 characters")]
        public string? CategoryDesciption { get; set; }

        public short? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; }
    }
}
