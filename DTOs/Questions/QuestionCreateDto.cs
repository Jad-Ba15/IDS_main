using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Questions
{
    public class QuestionCreateDto
    {
        [Required]
        public int QuizId { get; set; }

        [Required]
        public string QuestionText { get; set; }

        public string QuestionType { get; set; }
        public int OrderIndex { get; set; }
    }
}
