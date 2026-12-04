using DMSMS.Models;
using System.ComponentModel.DataAnnotations;

namespace DMSMS.Models
{
    public class Company
    {
        [Key]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(100)]
        public string CompanyName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;



        public string? Phone { get; set; }

        public string? Address { get; set; }

        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}