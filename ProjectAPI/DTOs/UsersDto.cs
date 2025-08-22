namespace ProjectAPI.DTOs
{
    public class UsersDto
    {
        public string Username { get; set; }
        public string Password { get; set; }   // plain text, hash later
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
