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
            => await _teamRepository.GetAllAsync();
        public async Task<Team?> GetByIdAsync(int id) 
            => await _teamRepository.GetByIdAsync(id);
        public async Task<Team> AddAsync(Team team) 
            => await _teamRepository.AddAsync(team);
        public async Task<Team?> UpdateAsync(Team team) 
            => await _teamRepository.UpdateAsync(team);
        public async Task<bool> DeleteAsync(int id) => 
            await _teamRepository.DeleteAsync(id);

        public async Task<IEnumerable<Team>> SearchAsync(string keyword) 
            => await _teamRepository.SearchAsync(keyword);
        public async Task<IEnumerable<Team>> FilterByPlayerCountAsync(int minPlayers, int maxPlayers) 
            => await _teamRepository.FilterByPlayerCountAsync(minPlayers, maxPlayers);
        public async Task<int> GetCountAsync() 
            => await _teamRepository.GetCountAsync();
    }
}
