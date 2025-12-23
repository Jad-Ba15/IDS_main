using System.ComponentModel.DataAnnotations;

public class LessonCreateDto
{
    [Required]
    public int CourseId { get; set; }

    [Required]
    public string Title { get; set; } = null!;

    public string? Content { get; set; }
    public string? VideoUrl { get; set; }

    [Required]
    public string LessonType { get; set; } = null!;

    public int OrderIndex { get; set; }
    public int? EstimatedDuration { get; set; }
}

