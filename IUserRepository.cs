using ProjectAPI.Models;

namespace ProjectAPI.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User> AddAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<bool> DeleteAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);

        Task<IEnumerable<User>> SearchAsync(string keyword); // search by username or email
        Task<IEnumerable<User>> FilterByRoleAsync(string role); // filter users by role
        Task<int> GetCountAsync(); // total count
    }
}
