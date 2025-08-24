using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectAPI.Models;
using ProjectAPI.Services;

namespace ProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class TeamsController : ControllerBase
    {
        private readonly TeamService _teamService;

        public TeamsController(TeamService teamService)
        {
            _teamService = teamService;
        }

       
        [HttpGet]
        [Authorize(Roles = "Admin,User")] 
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams()
        {
            return Ok(await _teamService.GetAllAsync());
        }

       
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")] 
        public async Task<ActionResult<Team>> GetTeam(int id)
        {
            var team = await _teamService.GetByIdAsync(id);
            if (team == null) return NotFound();
            return Ok(team);
        }

        
        [HttpPost]
        [Authorize(Roles = "Admin")] 
        public async Task<ActionResult> CreateTeam([FromBody] Team team)
        {
            var created = await _teamService.AddAsync(team);
            return CreatedAtAction(nameof(GetTeam), new { id = created.TeamId }, created);
        }

       
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<ActionResult> UpdateTeam(int id, [FromBody] Team team)
        {
            var existing = await _teamService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            team.TeamId = id;
            var updated = await _teamService.UpdateAsync(team);

            return updated != null ? NoContent() : BadRequest();
        }

        
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var deleted = await _teamService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
        [HttpGet("search")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest("Keyword is required.");

            var teams = await _teamService.SearchAsync(keyword);
            return Ok(teams);
        }

        
        [HttpGet("filter")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Filter([FromQuery] int minPlayers, [FromQuery] int maxPlayers)
        {
            if (minPlayers < 0 || maxPlayers < 0 || maxPlayers < minPlayers)
                return BadRequest("Invalid player count range.");

            var teams = await _teamService.FilterByPlayerCountAsync(minPlayers, maxPlayers);
            return Ok(teams);
        }

       
        [HttpGet("count")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetCount()
        {
            var count = await _teamService.GetCountAsync();
            return Ok(new { TotalTeams = count });
        }
    }
}
