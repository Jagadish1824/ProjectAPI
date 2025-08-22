using ProjectAPI.Models;
using System;

namespace ProjectAPI.Models
{
    public class Match
    {
        public int MatchId { get; set; }
        public DateTime MatchDate { get; set; }
        public string Location { get; set; }
        public string Result { get; set; } // e.g., "Team A wins", "Team B wins", "Draw"

        // Foreign Keys for two teams
        public int TeamAId { get; set; }
        public Team TeamA { get; set; }

        public int TeamBId { get; set; }
        public Team TeamB { get; set; }
    }
}
 