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

        // ======================
        // Authentication
        // ======================

        // Register new user
        public async Task<User?> RegisterAsync(User user)
        {
            var existingUser = await _userRepository.GetUserByEmailAsync(user.Email);
            if (existingUser != null)
                throw new InvalidOperationException("Email is already registered.");

            return await _userRepository.AddAsync(user);
        }

        // Login
        public async Task<User?> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null) return null;

            return user.PasswordHash == password ? user : null; // 🔒 Hash later
        }

        // ======================
        // CRUD
        // ======================

        // Get all users
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        // Get user by Id
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        // Update user
        public async Task<User?> UpdateAsync(User user)
        {
            return await _userRepository.UpdateAsync(user);
        }

        // Delete user
        public async Task<bool> DeleteAsync(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }
    }
}
