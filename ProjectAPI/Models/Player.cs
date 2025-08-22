using ProjectAPI.Models;

namespace ProjectAPI.Models
{
    public class Player
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; }
        public int PlayerAge { get; set; }

        // Foreign Key → Team
        public int TeamId { get; set; }
        public Team Team { get; set; }
    }
}
