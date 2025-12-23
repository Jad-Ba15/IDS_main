using System.ComponentModel.DataAnnotations;


    namespace IDS_main.DTOs.Courses
    {
        public class CourseCreateDto
        {
            public string Title { get; set; } = null!;
            public string Category { get; set; } = null!;
            public string ShortDescription { get; set; } = null!;

            public string? LongDescription { get; set; }   // optional
            public string? Thumbnail { get; set; }         // ✅ optional

            public int EstimatedDuration { get; set; }
            public string Difficulty { get; set; } = null!;
        }
    }

