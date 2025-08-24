using Microsoft.EntityFrameworkCore;
using ProjectAPI.Data;
using ProjectAPI.Interfaces;
using ProjectAPI.Models;

namespace ProjectAPI.Repositories
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly AppDbContext _context;

        public PlayerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Player>> GetAllAsync(string? search = null, int? minAge = null, int? maxAge = null, int? teamId = null)
        {
            var query = _context.Players.Include(p => p.Team).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.PlayerName.Contains(search));

            if (minAge.HasValue)
                query = query.Where(p => p.PlayerAge >= minAge.Value);

            if (maxAge.HasValue)
                query = query.Where(p => p.PlayerAge <= maxAge.Value);

            if (teamId.HasValue)
                query = query.Where(p => p.TeamId == teamId.Value);

            return await query.ToListAsync();
        }

        public async Task<int> GetCountAsync(string? search = null, int? minAge = null, int? maxAge = null, int? teamId = null)
        {
            var query = _context.Players.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.PlayerName.Contains(search));

            if (minAge.HasValue)
                query = query.Where(p => p.PlayerAge >= minAge.Value);

            if (maxAge.HasValue)
                query = query.Where(p => p.PlayerAge <= maxAge.Value);

            if (teamId.HasValue)
                query = query.Where(p => p.TeamId == teamId.Value);

            return await query.CountAsync();
        }

        public async Task<Player> GetByIdAsync(int id)
        {
            return await _context.Players
                .Include(p => p.Team)
                .FirstOrDefaultAsync(p => p.PlayerId == id);
        }

        public async Task<Player> AddAsync(Player player)
        {
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
            return player;
        }

        public async Task<Player> UpdateAsync(Player player)
        {
            _context.Players.Update(player);
            await _context.SaveChangesAsync();
            return player;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null) return false;

            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
