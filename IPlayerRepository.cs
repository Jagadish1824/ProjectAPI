using ProjectAPI.Models;

namespace ProjectAPI.Interfaces
{
    public interface IPlayerRepository
    {
        Task<IEnumerable<Player>> GetAllAsync(string? search = null, int? minAge = null, int? maxAge = null, int? teamId = null);
        Task<int> GetCountAsync(string? search = null, int? minAge = null, int? maxAge = null, int? teamId = null);
        Task<Player> GetByIdAsync(int id);
        Task<Player> AddAsync(Player player);
        Task<Player> UpdateAsync(Player player);
        Task<bool> DeleteAsync(int id);
    }
}
