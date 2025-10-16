using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementAPI.DTOs
{
    public class SystemAccountDTO
    {
        public short AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? AccountEmail { get; set; }
        public int? AccountRole { get; set; }
        public string? RoleName { get; set; }
    }

    public class CreateSystemAccountDTO
    {
        [Required]
        [StringLength(100)]
        public string AccountName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(70)]
        public string AccountEmail { get; set; } = null!;

        [Required]
        [StringLength(70)]
        public string AccountPassword { get; set; } = null!;

        public int? AccountRole { get; set; } = 1; // Default to staff role
    }

    public class UpdateSystemAccountDTO
    {
        [StringLength(100)]
        public string? AccountName { get; set; }

        [EmailAddress]
        [StringLength(70)]
        public string? AccountEmail { get; set; }

        [StringLength(70)]
        public string? AccountPassword { get; set; }

        public int? AccountRole { get; set; }
    }

    public class LoginDTO
    {
        [Required]
        [StringLength(100)]
        public string UsernameOrEmail { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }

    public class LoginResponseDTO
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public SystemAccountDTO? Account { get; set; }
        public string? Token { get; set; }
    }
}
