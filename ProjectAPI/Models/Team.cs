using ProjectAPI.Models;
using ProjectAPI.Models;
using System.Collections.Generic;

namespace ProjectAPI.Models
{
    public class Team
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; }

        // One-to-Many: Team → Players
        public ICollection<Player> Players { get; set; }

        // Navigation for Matches
        public ICollection<Match> MatchesAsTeamA { get; set; }
        public ICollection<Match> MatchesAsTeamB { get; set; }
    }
}
