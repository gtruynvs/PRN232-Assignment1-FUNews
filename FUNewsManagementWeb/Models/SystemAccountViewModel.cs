using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementWeb.Models
{
    public class SystemAccountViewModel
    {
        public short AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? AccountEmail { get; set; }
        public int? AccountRole { get; set; }
        public string? RoleName { get; set; }
    }

    public class CreateSystemAccountViewModel
    {
        [Required(ErrorMessage = "Account Name is required")]
        [StringLength(100, ErrorMessage = "Account Name cannot exceed 100 characters")]
        public string AccountName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(70, ErrorMessage = "Email cannot exceed 70 characters")]
        public string AccountEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(70, ErrorMessage = "Password cannot exceed 70 characters")]
        [DataType(DataType.Password)]
        public string AccountPassword { get; set; } = string.Empty;

        public int? AccountRole { get; set; } = 1; // Default to user role
    }

    public class UpdateSystemAccountViewModel
    {
        [StringLength(100, ErrorMessage = "Account Name cannot exceed 100 characters")]
        public string? AccountName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(70, ErrorMessage = "Email cannot exceed 70 characters")]
        public string? AccountEmail { get; set; }

        [StringLength(70, ErrorMessage = "Password cannot exceed 70 characters")]
        [DataType(DataType.Password)]
        public string? AccountPassword { get; set; }

        public int? AccountRole { get; set; }
    }

    public class ProfileViewModel
    {
        public short AccountId { get; set; }
        
        [Required(ErrorMessage = "Account Name is required")]
        [StringLength(100, ErrorMessage = "Account Name cannot exceed 100 characters")]
        public string AccountName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(70, ErrorMessage = "Email cannot exceed 70 characters")]
        public string AccountEmail { get; set; } = string.Empty;

        [StringLength(70, ErrorMessage = "Password cannot exceed 70 characters")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [Compare("NewPassword", ErrorMessage = "Password and confirmation password do not match")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }
    }
}
