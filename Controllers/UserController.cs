// Controllers/UserController.cs
using Microsoft.AspNetCore.Mvc;

public class UserController : Controller
{
    private readonly UserRepository _userRepository;

    public UserController(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpPost("/submit")]
    public IActionResult Submit(string username, string email)
    {
        try
        {
            // 1. Sanitize inputs
            string safeUsername = InputValidator.SanitizeUsername(username);
            string safeEmail = InputValidator.SanitizeEmail(email);
            string passwordHash = BCrypt.Net.BCrypt.HashPassword("defaultPassword");
            string role = "user";

            if (string.IsNullOrWhiteSpace(username))
                return BadRequest("Invalid input: Username cannot be empty.");

            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Invalid input: Email cannot be empty.");

            // 2. Store securely in DB
            _userRepository.AddUser(safeUsername, safeEmail, passwordHash, role);

            // 3. Return success response
            return Ok("User saved securely!");
        }
        catch (ArgumentException ex)
        {
            // Input validation failed
            return BadRequest($"Invalid input: {ex.Message}");
        }
        catch (Exception ex)
        {
            // General error handling
            return StatusCode(500, $"Server error: {ex.Message}");
        }
    }
}
