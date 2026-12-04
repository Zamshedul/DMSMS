using System.ComponentModel.DataAnnotations;

namespace DMSMS.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int RoleId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Company Company { get; set; } = null!;

        public UserRole UserRole { get; set; } = null!;
    }
}