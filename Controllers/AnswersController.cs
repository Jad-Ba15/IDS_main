using IDS_main.Data;
using IDS_main.Entities;
using IDS_main.DTOs.Answers;
using Microsoft.AspNetCore.Mvc;

namespace IDS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnswersController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public AnswersController(IdsDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(AnswerCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var answer = new Answer
            {
                QuestionId = dto.QuestionId,
                AnswerText = dto.AnswerText,
                IsCorrect = dto.IsCorrect,
                OrderIndex = dto.OrderIndex
            };

            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();

            return Ok(answer.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AnswerUpdateDto dto)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer == null) return NotFound();

            answer.AnswerText = dto.AnswerText;
            answer.IsCorrect = dto.IsCorrect;
            answer.OrderIndex = dto.OrderIndex;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
