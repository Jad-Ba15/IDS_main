using IDS_main.Data;
using IDS_main.Entities;
using IDS_main.DTOs.Quizzes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IDS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizzesController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public QuizzesController(IdsDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Quizzes.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(QuizCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var quiz = new Quiz
            {
                CourseId = dto.CourseId,
                LessonId = dto.LessonId,
                Title = dto.Title,
                PassingScore = dto.PassingScore
            };

            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();

            return Ok(quiz.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, QuizUpdateDto dto)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null) return NotFound();

            quiz.Title = dto.Title;
            quiz.PassingScore = dto.PassingScore;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
