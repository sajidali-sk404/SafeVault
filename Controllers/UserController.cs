// Controllers/UserController.cs
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
public class UserController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly ILogger<UserController>? _logger;

    public UserController(IUserRepository userRepository, ILogger<UserController>? logger = null)
    {
        _authService = new AuthService(userRepository);
        _logger = logger;
    }

    [HttpPost("/submit")]
    public IActionResult Submit([FromBody] SubmitRequest? request)
    {
        if (request is null)
            return BadRequest(new { error = "Request body is required." });

        var username = request.Username ?? string.Empty;
        var email = request.Email ?? string.Empty;
        var password = string.IsNullOrEmpty(request.Password)
            ? GenerateRandomPassword()
            : request.Password;

        return Submit(username, email, password);
    }

    [NonAction]
    public IActionResult Submit(string username, string email, string? password = null)
    {
        try
        {
            var userPassword = string.IsNullOrEmpty(password) ? GenerateRandomPassword() : password;

            // Public submissions are always created with the least-privileged role.
            var user = _authService.CreateUser(username, email, userPassword, "user");

            return Ok(
                new
                {
                    message = "User saved securely!",
                    user = new { username = user.Username, email = user.Email, role = user.Role },
                }
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Unexpected error while submitting a user.");
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }

    [HttpGet("/dashboard")]
    [Authorize]
    public IActionResult Dashboard()
    {
        return Ok(
            new
            {
                message = "Welcome to your dashboard.",
                username = User.Identity?.Name,
                role = User.FindFirstValue(ClaimTypes.Role),
            }
        );
    }

    private static string GenerateRandomPassword()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)) + "aA1!";
    }
}
