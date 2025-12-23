using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Answers
{
    public class AnswerUpdateDto
    {
        [Required]
        public string AnswerText { get; set; }

        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
    }
}
