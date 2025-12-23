using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Quizzes
{
    public class QuizUpdateDto
    {
        [Required]
        public string Title { get; set; }

        public int PassingScore { get; set; }
    }
}
