using ProjectAPI.Interfaces;
using ProjectAPI.Models;

namespace ProjectAPI.Services
{
    public class TeamService
    {
        private readonly ITeamRepository _teamRepository;

        public TeamService(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public async Task<IEnumerable<Team>> GetAllAsync()
        {
            return await _teamRepository.GetAllAsync();
        }

        public async Task<Team?> GetByIdAsync(int id)
        {
            return await _teamRepository.GetByIdAsync(id);
        }

        public async Task<Team> AddAsync(Team team)
        {
            return await _teamRepository.AddAsync(team);
        }

        public async Task<Team?> UpdateAsync(Team team)
        {
            return await _teamRepository.UpdateAsync(team);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _teamRepository.DeleteAsync(id);
        }
    }
}
