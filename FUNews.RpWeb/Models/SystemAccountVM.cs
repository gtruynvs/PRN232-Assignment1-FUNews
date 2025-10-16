using System.ComponentModel.DataAnnotations;

namespace FUNews.RpWeb.Models
{
    public class SystemAccountVM
    {
        public short AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? AccountEmail { get; set; }
        public int? AccountRole { get; set; }
        public string? RoleName { get; set; }
        public bool? AccountStatus { get; set; }
    }

    public class CreateSystemAccountDTO
    {
        [Required(ErrorMessage = "Account Name is required")]
        [StringLength(100, ErrorMessage = "Account Name cannot exceed 100 characters")]
        public string AccountName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(70, ErrorMessage = "Email cannot exceed 70 characters")]
        public string AccountEmail { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(70, ErrorMessage = "Password cannot exceed 70 characters")]
        public string AccountPassword { get; set; } = null!;

        public int? AccountRole { get; set; } = 1; // Default to staff role
        public bool? AccountStatus { get; set; } = true;
    }

    public class UpdateSystemAccountDTO
    {
        [StringLength(100, ErrorMessage = "Account Name cannot exceed 100 characters")]
        public string? AccountName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(70, ErrorMessage = "Email cannot exceed 70 characters")]
        public string? AccountEmail { get; set; }

        [StringLength(70, ErrorMessage = "Password cannot exceed 70 characters")]
        public string? AccountPassword { get; set; }

        public int? AccountRole { get; set; }
        public bool? AccountStatus { get; set; }
    }

    public class LoginDTO
    {
        [Required(ErrorMessage = "Username or Email is required")]
        [StringLength(100, ErrorMessage = "Username or Email cannot exceed 100 characters")]
        public string UsernameOrEmail { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = null!;
    }

    public class LoginResponseDTO
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public SystemAccountVM? Account { get; set; }
        public string? Token { get; set; }
    }

    public class UserSession
    {
        public short AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? AccountEmail { get; set; }
        public int? AccountRole { get; set; }
        public string? RoleName { get; set; }
    }
}
