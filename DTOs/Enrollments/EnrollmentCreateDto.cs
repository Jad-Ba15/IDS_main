namespace IDS_main.DTOs.Enrollments
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public DateTime? EnrolledAt { get; set; } // ✅ FIX
    }
}

