using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectAPI.Models;
using ProjectAPI.Services;

namespace ProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class MatchesController : ControllerBase
    {
        private readonly MatchService _matchService;

        public MatchesController(MatchService matchService)
        {
            _matchService = matchService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Match>>> GetMatches()
        {
            var matches = await _matchService.GetAllAsync();
            return Ok(matches);
        }

      
        [HttpGet("{id}")]
        public async Task<ActionResult<Match>> GetMatch(int id)
        {
            var match = await _matchService.GetByIdAsync(id);
            if (match == null) return NotFound(new { Message = "Match not found" });

            return Ok(match);
        }

      
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateMatch([FromBody] Match match)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _matchService.AddAsync(match);
            return CreatedAtAction(nameof(GetMatch), new { id = created.MatchId }, created);
        }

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
