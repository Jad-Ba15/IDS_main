using IDS_main.Data;
using IDS_main.DTOs.Enrollments;
using IDS_main.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IDS_main.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public EnrollmentsController(IdsDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET: api/Enrollments
        // Admin / Instructor
        // =========================
        [Authorize(Roles = "Instructor")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var enrollments = await _context.Enrollments
                .Select(e => new EnrollmentDto
                {
                    Id = e.Id,
                    UserId = e.UserId,
                    CourseId = e.CourseId,
                    EnrolledAt = e.EnrolledAt
                })
                .ToListAsync();

            return Ok(enrollments);
        }

        // =========================
        // GET: api/Enrollments/user/5
        // Student enrollments
        // =========================
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var enrollments = await _context.Enrollments
                .Where(e => e.UserId == userId)
                .Select(e => new EnrollmentDto
                {
                    Id = e.Id,
                    UserId = e.UserId,
                    CourseId = e.CourseId,
                    EnrolledAt = e.EnrolledAt
                })
                .ToListAsync();

            return Ok(enrollments);
        }

        // =========================
        // POST: api/Enrollments
        // =========================
        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var exists = await _context.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (exists)
                return BadRequest("Already enrolled");

            var enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrolledAt = DateTime.UtcNow
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }

}

