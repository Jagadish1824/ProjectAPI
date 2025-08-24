using ProjectAPI.Interfaces;
using ProjectAPI.Models;

namespace ProjectAPI.Services
{
    public class MatchService
    {
        private readonly IMatchRepository _matchRepository;

        public MatchService(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;
        }

        public async Task<IEnumerable<Match>> GetAllAsync()
        {
            return await _matchRepository.GetAllAsync();
        }

        public async Task<Match?> GetByIdAsync(int id)
        {
            return await _matchRepository.GetByIdAsync(id);
        }

        public async Task<Match> AddAsync(Match match)
        {
            return await _matchRepository.AddAsync(match);
        }

        public async Task<Match?> UpdateAsync(Match match)
        {
            return await _matchRepository.UpdateAsync(match);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _matchRepository.DeleteAsync(id);
        }
    }
}
