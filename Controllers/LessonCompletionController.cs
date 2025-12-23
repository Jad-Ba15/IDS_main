using IDS_main.Data;
using IDS_main.DTOs.LessonCompletion;
using IDS_main.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IDS_main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class LessonCompletionController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public LessonCompletionController(IdsDbContext context)
        {
            _context = context;
        }

        // =========================================
        // POST: api/LessonCompletion
        // Complete a lesson
        // =========================================
        [HttpPost]
        public async Task<IActionResult> CompleteLesson(
            [FromBody] LessonCompletionCreateDto dto)
        {
            // 1️⃣ Get userId from JWT
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            // 2️⃣ Check lesson exists
            var lesson = await _context.Lessons
                .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

            if (lesson == null)
                return NotFound("Lesson not found");

            // 3️⃣ Check enrollment exists
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e =>
                    e.UserId == userId &&
                    e.CourseId == lesson.CourseId);

            if (enrollment == null)
                return BadRequest("User is not enrolled in this course");

            // 4️⃣ Prevent duplicate completion
            var alreadyCompleted = await _context.LessonCompletions
                .AnyAsync(lc =>
                    lc.UserId == userId &&
                    lc.LessonId == dto.LessonId);

            if (alreadyCompleted)
                return BadRequest("Lesson already completed");

            // 5️⃣ Create completion record
            var completion = new LessonCompletion
            {
                UserId = userId,
                LessonId = dto.LessonId,
                CompletedAt = DateTime.UtcNow
            };

            _context.LessonCompletions.Add(completion);

            // 6️⃣ Update progress
            var totalLessons = await _context.Lessons
                .CountAsync(l => l.CourseId == lesson.CourseId);

            var completedLessons = await _context.LessonCompletions
                .CountAsync(lc =>
                    lc.UserId == userId &&
                    lc.Lesson.CourseId == lesson.CourseId);

            enrollment.ProgressPercentage =
                totalLessons == 0
                    ? 0
                    : Math.Round((decimal)completedLessons / totalLessons * 100, 2);

            // 7️⃣ Mark course completed if 100%
            if (enrollment.ProgressPercentage == 100)
                enrollment.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Lesson completed successfully",
                progress = enrollment.ProgressPercentage
            });
        }
    }
}
