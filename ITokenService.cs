using ProjectAPI.Models;

namespace ProjectAPI.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}