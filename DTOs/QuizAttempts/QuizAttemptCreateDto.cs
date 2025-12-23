using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.QuizAttempts
{
    public class QuizAttemptCreateDto
    {
        [Required]
        public int QuizId { get; set; }

        [Required]
        public int UserId { get; set; }

        public int EarnedPoints { get; set; }
        public int TotalPoints { get; set; }
    }
}
