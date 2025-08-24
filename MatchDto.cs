using ProjectAPI.Models;

namespace ProjectAPI.DTOs
{
    public class MatchDto
    {
        public DateTime MatchDate { get; set; }
        public string Location { get; set; }
        public string Result { get; set; }
        public int TeamAId { get; set; }
        public int TeamBId { get; set; }
    }
}
