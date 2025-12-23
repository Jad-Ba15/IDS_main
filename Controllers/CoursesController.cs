using IDS_main.Data;
using IDS_main.DTOs.Courses;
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
    public class CoursesController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public CoursesController(IdsDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Courses.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            return course == null ? NotFound() : Ok(course);
        }


        [Authorize(Roles = "Instructor")]
        [HttpPost]
        public async Task<IActionResult> CreateCourse(CourseCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var course = new Course
            {
                Title = dto.Title,
                Category = dto.Category,
                ShortDescription = dto.ShortDescription,
                LongDescription = dto.LongDescription,
                Thumbnail = dto.Thumbnail, // ✅ safe
                EstimatedDuration = dto.EstimatedDuration,
                Difficulty = dto.Difficulty,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsPublished = false
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = course.Id }, course);
        }

        [Authorize(Roles = "Instructor")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CourseUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            // 🔹 Update only sent fields
            if (dto.Title != null)
                course.Title = dto.Title;

            if (dto.Category != null)
                course.Category = dto.Category;

            if (dto.ShortDescription != null)
                course.ShortDescription = dto.ShortDescription;

            if (dto.LongDescription != null)
                course.LongDescription = dto.LongDescription;

            // ✅ HERE IS THUMBNAIL UPDATE
            if (dto.Thumbnail != null)
                course.Thumbnail = dto.Thumbnail;

            if (dto.EstimatedDuration.HasValue)
                course.EstimatedDuration = dto.EstimatedDuration.Value;

            if (dto.Difficulty != null)
                course.Difficulty = dto.Difficulty;

            // 🔹 Always update UpdatedAt
            course.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent(); // 204
        }




        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
