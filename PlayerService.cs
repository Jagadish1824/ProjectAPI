using ProjectAPI.Interfaces;
using ProjectAPI.Models;

namespace ProjectAPI.Services
{
    public class PlayerService
    {
        private readonly IPlayerRepository _playerRepository;

        public PlayerService(IPlayerRepository playerRepository)
        {
            _playerRepository = playerRepository;
        }

        public async Task<IEnumerable<Player>> GetAllAsync(string? search = null, int? minAge = null, int? maxAge = null, int? teamId = null)
        {
            return await _playerRepository.GetAllAsync(search, minAge, maxAge, teamId);
        }

        public async Task<int> GetCountAsync(string? search = null, int? minAge = null, int? maxAge = null, int? teamId = null)
        {
            return await _playerRepository.GetCountAsync(search, minAge, maxAge, teamId);
        }

        public async Task<Player?> GetByIdAsync(int id)
        {
            return await _playerRepository.GetByIdAsync(id);
        }

        public async Task<Player> AddAsync(Player player)
        {
            return await _playerRepository.AddAsync(player);
        }

        public async Task<Player?> UpdateAsync(Player player)
        {
            return await _playerRepository.UpdateAsync(player);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _playerRepository.DeleteAsync(id);
        }
    }
}
