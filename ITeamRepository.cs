using ProjectAPI.Models;

namespace ProjectAPI.Interfaces
{
    public interface ITeamRepository
    {
        Task<IEnumerable<Team>> GetAllAsync();
        Task<Team> GetByIdAsync(int id);
        Task<Team> AddAsync(Team team);
        Task<Team> UpdateAsync(Team team);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<Team>> SearchAsync(string keyword);    // Search by name
        Task<IEnumerable<Team>> FilterByPlayerCountAsync(int minPlayers, int maxPlayers); // Filter by number of players
        Task<int> GetCountAsync();  // Total team count
    }
}
