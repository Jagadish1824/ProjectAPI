using Microsoft.AspNetCore.Mvc;
using ProjectAPI.DTOs;
using ProjectAPI.Models;
using ProjectAPI.Services;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }


    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = new User
        {
            Username=dto.Username,
            Email = dto.Email,
            PasswordHash = dto.Password, 
            Role = dto.Role
        };

        var result = await _userService.RegisterAsync(user);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userService.LoginAsync(dto.Email, dto.Password);
        if (user == null)
            return Unauthorized("Invalid credentials");

        return Ok(new { Token = "dummy_token_here" });
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] User user)
    {
        if (id != user.UserId) return BadRequest("User ID mismatch");

        var updated = await _userService.UpdateAsync(user);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _userService.DeleteAsync(id);
        if (!success) return NotFound();

        return NoContent();
    }
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest("Keyword is required.");

        var users = await _userService.SearchAsync(keyword);
        return Ok(users);
    }

    [HttpGet("filter")]
    public async Task<IActionResult> FilterByRole([FromQuery] string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return BadRequest("Role is required.");

        var users = await _userService.FilterByRoleAsync(role);
        return Ok(users);
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetCount()
    {
        var count = await _userService.GetCountAsync();
        return Ok(new { TotalUsers = count });
    }

}
