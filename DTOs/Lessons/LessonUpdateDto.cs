using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Lessons
{
    public class LessonUpdateDto
    {
        [Required]
        public string Title { get; set; }

        public string? Content { get; set; }
        public string? VideoUrl { get; set; }
        public int OrderIndex { get; set; }
    }
}
