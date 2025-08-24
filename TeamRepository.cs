using Microsoft.EntityFrameworkCore;
using ProjectAPI.Data;
using ProjectAPI.Interfaces;
using ProjectAPI.Models;

namespace ProjectAPI.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly AppDbContext _context;
        public TeamRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Team>> GetAllAsync()
        {
            return await _context.Teams.Include(t => t.Players).ToListAsync();
        }

        public async Task<Team> GetByIdAsync(int id)
        {
            return await _context.Teams
                .Include(t => t.Players)
                .FirstOrDefaultAsync(t => t.TeamId == id);
        }

        public async Task<Team> AddAsync(Team team)
        {
            _context.Teams.Add(team);
            await _context.SaveChangesAsync();
            return team;
        }

        public async Task<Team> UpdateAsync(Team team)
        {
            _context.Teams.Update(team);
            await _context.SaveChangesAsync();
            return team;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team == null) return false;

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();
            return true;
        }

        // NEW METHODS
        public async Task<IEnumerable<Team>> SearchAsync(string keyword)
        {
            return await _context.Teams
                .Include(t => t.Players)
                .Where(t => t.TeamName.Contains(keyword))
                .ToListAsync();
        }

        public async Task<IEnumerable<Team>> FilterByPlayerCountAsync(int minPlayers, int maxPlayers)
        {
            return await _context.Teams
                .Include(t => t.Players)
                .Where(t => t.Players.Count >= minPlayers && t.Players.Count <= maxPlayers)
                .ToListAsync();
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.Teams.CountAsync();
        }
    }
}
