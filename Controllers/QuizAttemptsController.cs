using IDS_main.Data;
using IDS_main.Entities;
using IDS_main.DTOs.QuizAttempts;
using Microsoft.AspNetCore.Mvc;

namespace IDS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizAttemptsController : ControllerBase
    {
        private readonly IdsDbContext _context;

        public QuizAttemptsController(IdsDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(QuizAttemptCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var attempt = new QuizAttempt
            {
                QuizId = dto.QuizId,
                UserId = dto.UserId,
                EarnedPoints = dto.EarnedPoints,
                TotalPoints = dto.TotalPoints,
                StartedAt = DateTime.UtcNow
            };

            _context.QuizAttempts.Add(attempt);
            await _context.SaveChangesAsync();

            return Ok(attempt.Id);
        }
    }
}
