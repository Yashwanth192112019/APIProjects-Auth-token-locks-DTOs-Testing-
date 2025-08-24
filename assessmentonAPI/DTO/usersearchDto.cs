using System.ComponentModel.DataAnnotations;

namespace assessmentonAPI.DTO
{
    public class usersearchDto
    {
        public string? UserId { get; set; }

        public string? UserName { get; set; }

        public string? Email { get; set; }

        public string? Role { get; set; }
    }
}
