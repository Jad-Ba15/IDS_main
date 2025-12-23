using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Users
{
    public class UserCreateDto
    {
        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(8)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } = "User";

        public string? Status { get; set; } = "Active";
    }
}
