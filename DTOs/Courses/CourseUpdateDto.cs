using System.ComponentModel.DataAnnotations;

namespace IDS_main.DTOs.Courses
{
    public class CourseUpdateDto
    {
        public string? Title { get; set; }
        public string? Category { get; set; }
        public string? ShortDescription { get; set; }
        public string? LongDescription { get; set; }
        public string? Thumbnail { get; set; }
        public int? EstimatedDuration { get; set; }
        public string? Difficulty { get; set; }
    }
}