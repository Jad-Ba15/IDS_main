using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Users
{
    public class UserUpdateDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Role { get; set; }

        public string? Status { get; set; }
    }
}
