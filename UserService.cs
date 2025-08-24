using ProjectAPI.Interfaces;
using ProjectAPI.Models;

namespace ProjectAPI.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Register new user
        public async Task<User?> RegisterAsync(User user)
        {
            
            var existingUser = await _userRepository.GetUserByEmailAsync(user.Email);
            if (existingUser != null)
                throw new InvalidOperationException("Email is already registered.");

            return await _userRepository.AddAsync(user);
        }

        // Login user
        public async Task<User?> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null) return null;

            // For now compare plain text, later hash and compare
            return user.PasswordHash == password ? user : null;
        }


        public async Task<IEnumerable<User>> GetAllAsync() => await _userRepository.GetAllAsync();
        public async Task<User?> GetByIdAsync(int id) => await _userRepository.GetByIdAsync(id);
        public async Task<User?> UpdateAsync(User user) => await _userRepository.UpdateAsync(user);
        public async Task<bool> DeleteAsync(int id) => await _userRepository.DeleteAsync(id);

        public async Task<IEnumerable<User>> SearchAsync(string keyword) => await _userRepository.SearchAsync(keyword);
        public async Task<IEnumerable<User>> FilterByRoleAsync(string role) => await _userRepository.FilterByRoleAsync(role);
        public async Task<int> GetCountAsync() => await _userRepository.GetCountAsync();
    }
}
