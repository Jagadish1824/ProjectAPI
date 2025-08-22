using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectAPI.Models;
using ProjectAPI.Services;

namespace ProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ✅ All endpoints require JWT
    public class MatchesController : ControllerBase
    {
        private readonly MatchService _matchService;

        public MatchesController(MatchService matchService)
        {
            _matchService = matchService;
        }

        // ✅ GET: api/matches (All authorized users can view matches)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Match>>> GetMatches()
        {
            var matches = await _matchService.GetAllAsync();
            return Ok(matches);
        }

        // ✅ GET: api/matches/{id} (All authorized users can view match by ID)
        [HttpGet("{id}")]
        public async Task<ActionResult<Match>> GetMatch(int id)
        {
            var match = await _matchService.GetByIdAsync(id);
            if (match == null) return NotFound(new { Message = "Match not found" });

            return Ok(match);
        }

        // ✅ POST: api/matches (Only Admin can create matches)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateMatch([FromBody] Match match)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _matchService.AddAsync(match);
            return CreatedAtAction(nameof(GetMatch), new { id = created.MatchId }, created);
        }

        // ✅ PUT: api/matches/{id} (Only Admin can update matches)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateMatch(int id, [FromBody] Match match)
        {
            var existing = await _matchService.GetByIdAsync(id);
            if (existing == null) return NotFound(new { Message = "Match not found" });

            match.MatchId = id;
            var updated = await _matchService.UpdateAsync(match);

            return updated != null ? NoContent() : BadRequest(new { Message = "Update failed" });
        }

        // ✅ DELETE: api/matches/{id} (Only Admin can delete matches)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMatch(int id)
        {
            var deleted = await _matchService.DeleteAsync(id);
            if (!deleted) return NotFound(new { Message = "Match not found" });

            return NoContent();
        }
    }
}
