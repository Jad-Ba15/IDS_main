using IDS_main.Data;
using IDS_main.Entities;
using IDS_main.DTOs.Questions;
using Microsoft.AspNetCore.Mvc;

namespace IDS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionsController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public QuestionsController(IdsDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(QuestionCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var question = new Question
            {
                QuizId = dto.QuizId,
                QuestionText = dto.QuestionText,
                QuestionType = dto.QuestionType,
                OrderIndex = dto.OrderIndex,
                CreatedAt = DateTime.UtcNow
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return Ok(question.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, QuestionUpdateDto dto)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound();

            question.QuestionText = dto.QuestionText;
            question.QuestionType = dto.QuestionType;
            question.OrderIndex = dto.OrderIndex;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
