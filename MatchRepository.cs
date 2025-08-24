using Microsoft.EntityFrameworkCore;
using ProjectAPI.Data;
using ProjectAPI.Interfaces;
using ProjectAPI.Models;

namespace ProjectAPI.Repositories
{
    public class MatchRepository : IMatchRepository
    {
        private readonly AppDbContext _context;

        public MatchRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Match>> GetAllAsync()
        {
            return await _context.Matches
                .Include(m => m.TeamA)               // Include TeamA
                    .ThenInclude(t => t.Players)    // Include Players of TeamA
                .Include(m => m.TeamB)               // Include TeamB
                    .ThenInclude(t => t.Players)    // Include Players of TeamB
                .ToListAsync();
        }

        public async Task<Match> GetByIdAsync(int id)
        {
            return await _context.Matches
                .Include(m => m.TeamA)
                    .ThenInclude(t => t.Players)
                .Include(m => m.TeamB)
                    .ThenInclude(t => t.Players)
                .FirstOrDefaultAsync(m => m.MatchId == id);
        }

        public async Task<Match> AddAsync(Match match)
        {
            _context.Matches.Add(match);
            await _context.SaveChangesAsync();
            return match;
        }

        public async Task<Match> UpdateAsync(Match match)
        {
            _context.Matches.Update(match);
            await _context.SaveChangesAsync();
            return match;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null) return false;

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
