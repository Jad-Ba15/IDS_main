using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Questions
{
    public class QuestionUpdateDto
    {
        [Required]
        public string QuestionText { get; set; }

        public string QuestionType { get; set; }
        public int OrderIndex { get; set; }
    }
}
