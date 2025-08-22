namespace ProjectAPI.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string PasswordHash { get; set; }  // hashed password
        public string Email { get; set; }
        public string Role { get; set; }          // e.g. "Admin", "Coach", "Player"
    }
}
