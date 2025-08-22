using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectAPI.Models;
using ProjectAPI.Services;

namespace ProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ✅ Protects the whole controller with JWT
    public class PlayersController : ControllerBase
    {
        private readonly PlayerService _playerService;

        public PlayersController(PlayerService playerService)
        {
            _playerService = playerService;
        }

        // ✅ GET: api/players
        [HttpGet]
        [AllowAnonymous] // optional → allows public access
        public async Task<ActionResult<IEnumerable<Player>>> GetPlayers()
        {
            var players = await _playerService.GetAllAsync();
            return Ok(players);
        }

        // ✅ GET: api/players/{id}
        [HttpGet("{id}")]
        [AllowAnonymous] // optional → allows public access
        public async Task<ActionResult<Player>> GetPlayer(int id)
        {
            var player = await _playerService.GetByIdAsync(id);
            if (player == null) return NotFound();
            return Ok(player);
        }

        // ✅ POST: api/players
        [HttpPost]
        [Authorize(Roles = "Admin")] // Only admins can add players
        public async Task<ActionResult> CreatePlayer([FromBody] Player player)
        {
            var created = await _playerService.AddAsync(player);
            return CreatedAtAction(nameof(GetPlayer), new { id = created.PlayerId }, created);
        }

        // ✅ PUT: api/players/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] // Only admins can update
        public async Task<ActionResult> UpdatePlayer(int id, [FromBody] Player player)
        {
            var existing = await _playerService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            player.PlayerId = id;
            var updated = await _playerService.UpdateAsync(player);

            return updated != null ? NoContent() : BadRequest();
        }

        // ✅ DELETE: api/players/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Only admins can delete
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var deleted = await _playerService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
