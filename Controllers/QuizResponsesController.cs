using IDS_main.Data;
using IDS_main.Entities;
using IDS_main.DTOs.QuizResponses;
using Microsoft.AspNetCore.Mvc;

namespace IDS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizResponsesController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public QuizResponsesController(IdsDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(QuizResponseCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = new QuizResponse
            {
                AttemptId = dto.AttemptId,
                QuestionId = dto.QuestionId,
                SelectedAnswerId = dto.SelectedAnswerId,
                TextAnswer = dto.TextAnswer,
                IsCorrect = false
            };

            _context.QuizResponses.Add(response);
            await _context.SaveChangesAsync();

            return Ok(response.Id);
        }
    }
}
