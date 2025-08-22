using Microsoft.AspNetCore.Mvc;
using ProjectAPI.DTOs;
using ProjectAPI.Interfaces;
using ProjectAPI.Models;

namespace ProjectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly ITokenService _tokenService;

        public TokenController(IUserRepository userRepo, ITokenService tokenService)
        {
            _userRepo = userRepo;
            _tokenService = tokenService;
        }

        // ✅ Register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UsersDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if email already exists
            var existingUser = await _userRepo.GetUserByEmailAsync(dto.Email);
            if (existingUser != null)
                return BadRequest("Email already registered.");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = dto.Password, // ⚠️ In real apps: hash this!
                Role = dto.Role
            };

            await _userRepo.AddAsync(user);
            return Ok("User registered successfully!");
        }

        // ✅ Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsersDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Get user by email
            var user = await _userRepo.GetUserByEmailAsync(dto.Email);
            if (user == null || user.PasswordHash != dto.Password)
                return Unauthorized("Invalid email or password.");

            // Generate token
            var token = _tokenService.GenerateToken(user);
            return Ok(new { Token = token });
        }
    }
}
