using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.QuizResponses
{
    public class QuizResponseCreateDto
    {
        [Required]
        public int AttemptId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        public int? SelectedAnswerId { get; set; }
        public string? TextAnswer { get; set; }
    }
}
