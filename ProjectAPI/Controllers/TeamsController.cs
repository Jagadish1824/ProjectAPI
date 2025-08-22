using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectAPI.Models;
using ProjectAPI.Services;

namespace ProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ✅ Secures all endpoints in this controller
    public class TeamsController : ControllerBase
    {
        private readonly TeamService _teamService;

        public TeamsController(TeamService teamService)
        {
            _teamService = teamService;
        }

        // GET: api/teams
        [HttpGet]
        [Authorize(Roles = "Admin,User")] // ✅ Both Admin & User can view teams
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams()
        {
            return Ok(await _teamService.GetAllAsync());
        }

        // GET: api/teams/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")] // ✅ Both Admin & User can view team
        public async Task<ActionResult<Team>> GetTeam(int id)
        {
            var team = await _teamService.GetByIdAsync(id);
            if (team == null) return NotFound();
            return Ok(team);
        }

        // POST: api/teams
        [HttpPost]
        [Authorize(Roles = "Admin")] // ✅ Only Admin can create team
        public async Task<ActionResult> CreateTeam([FromBody] Team team)
        {
            var created = await _teamService.AddAsync(team);
            return CreatedAtAction(nameof(GetTeam), new { id = created.TeamId }, created);
        }

        // PUT: api/teams/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] // ✅ Only Admin can update team
        public async Task<ActionResult> UpdateTeam(int id, [FromBody] Team team)
        {
            var existing = await _teamService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            team.TeamId = id;
            var updated = await _teamService.UpdateAsync(team);

            return updated != null ? NoContent() : BadRequest();
        }

        // DELETE: api/teams/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // ✅ Only Admin can delete team
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var deleted = await _teamService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
