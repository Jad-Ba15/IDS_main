using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Quizzes
{
    public class QuizCreateDto
    {
        [Required]
        public int CourseId { get; set; }

        public int? LessonId { get; set; }

        [Required]
        public string Title { get; set; }

        public int PassingScore { get; set; }
    }
}
