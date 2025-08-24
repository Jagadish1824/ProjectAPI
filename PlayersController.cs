using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectAPI.Models;
using ProjectAPI.Services;

namespace ProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class PlayersController : ControllerBase
    {
        private readonly PlayerService _playerService;

        public PlayersController(PlayerService playerService)
        {
            _playerService = playerService;
        }

        [HttpGet]
        [AllowAnonymous] 
        public async Task<ActionResult<IEnumerable<Player>>> GetPlayers()
        {
            var players = await _playerService.GetAllAsync();
            return Ok(players);
        }

        [HttpGet("{id}")]
        [AllowAnonymous] 
        public async Task<ActionResult<Player>> GetPlayer(int id)
        {
            var player = await _playerService.GetByIdAsync(id);
            if (player == null) return NotFound();
            return Ok(player);
        }

        
        [HttpPost]
        [Authorize(Roles = "Admin")] 
        public async Task<ActionResult> CreatePlayer([FromBody] Player player)
        {
            var created = await _playerService.AddAsync(player);
            return CreatedAtAction(nameof(GetPlayer), new { id = created.PlayerId }, created);
        }

        
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<ActionResult> UpdatePlayer(int id, [FromBody] Player player)
        {
            var existing = await _playerService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            player.PlayerId = id;
            var updated = await _playerService.UpdateAsync(player);

            return updated != null ? NoContent() : BadRequest();
        }

        
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var deleted = await _playerService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
        /*[HttpGet]
        [AllowAn]
        public async Task<ActionResult<IEnumerable<Player>>> GetPlayers(
            [FromQuery] string? search,
            [FromQuery] int? minAge,
            [FromQuery] int? maxAge,
            [FromQuery] int? teamId)
        {
            var players = await _playerService.GetAllAsync(search, minAge, maxAge, teamId);
            return Ok(players);
        }

        
        [HttpGet("count")]
        [AllowAnonymous]
        public async Task<ActionResult<int>> GetPlayersCount(
            [FromQuery] string? search,
            [FromQuery] int? minAge,
            [FromQuery] int? maxAge,
            [FromQuery] int? teamId)
        {
            var count = await _playerService.GetCountAsync(search, minAge, maxAge, teamId);
            return Ok(count);
        }*/
    }
}
