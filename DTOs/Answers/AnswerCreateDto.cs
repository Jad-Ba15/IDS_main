using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Answers
{
    public class AnswerCreateDto
    {
        [Required]
        public int QuestionId { get; set; }

        [Required]
        public string AnswerText { get; set; }

        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
    }
}
