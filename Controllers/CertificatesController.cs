using IDS_main.Data;
using IDS_main.Entities;
using IDS_main.DTOs.Certificates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IDS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CertificatesController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public CertificatesController(IdsDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CertificateCreateDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // 1️⃣ Check course exists
            var courseExists = await _context.Courses.AnyAsync(c => c.Id == dto.CourseId);
            if (!courseExists)
                return NotFound("Course not found");

            // 2️⃣ Check enrollment
            var enrolled = await _context.Enrollments.AnyAsync(e =>
                e.UserId == userId && e.CourseId == dto.CourseId);

            if (!enrolled)
                return BadRequest("User is not enrolled in this course");

            // 3️⃣ Check certificate already exists
            var alreadyIssued = await _context.Certificates.AnyAsync(c =>
                c.UserId == userId && c.CourseId == dto.CourseId);

            if (alreadyIssued)
                return BadRequest("Certificate already issued");

            // 4️⃣ Create certificate
            var certificate = new Certificate
            {
                CourseId = dto.CourseId,
                UserId = userId,
                VerificationCode = Guid.NewGuid().ToString("N"),
                GeneratedAt = DateTime.UtcNow
            };

            _context.Certificates.Add(certificate);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                certificate.Id,
                certificate.VerificationCode
            });
        }
    }
}
