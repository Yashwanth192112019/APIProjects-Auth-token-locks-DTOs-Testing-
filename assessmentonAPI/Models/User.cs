using System.ComponentModel.DataAnnotations;

namespace assessmentonAPI.Models
{
    public class User
    {
        [Key]
        public string UserId { get; set; }  

        [Required]
        [MaxLength(100)]
        public string? UserName { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        public string? PasswordHash { get; set; }

        [Required]
        [MaxLength(50)]
        public string Role { get; set; }
    }
}
