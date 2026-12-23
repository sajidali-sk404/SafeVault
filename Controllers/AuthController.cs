// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly TokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        AuthService authService,
        TokenService tokenService,
        ILogger<AuthController> logger
    )
    {
        _authService = authService;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("/register")]
    public IActionResult Register([FromBody] RegisterRequest? request)
    {
        if (request is null)
            return BadRequest(new { error = "Request body is required." });

        try
        {
            // Never accept a role from the client: self-registration always creates a "user".
            var user = _authService.CreateUser(
                request.Username ?? string.Empty,
                request.Email ?? string.Empty,
                request.Password ?? string.Empty,
                "user"
            );

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    message = "User registered successfully.",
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
            _logger.LogError(ex, "Unexpected error during registration.");
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }

    [HttpPost("/login")]
    public IActionResult Login([FromBody] LoginRequest? request)
    {
        if (request is null)
            return BadRequest(new { error = "Request body is required." });

        try
        {
            var user = _authService.Authenticate(
                request.Username ?? string.Empty,
                request.Password ?? string.Empty
            );

            if (user is null)
                return Unauthorized(new { error = "Invalid username or password." });

            var token = _tokenService.GenerateToken(user);

            return Ok(
                new
                {
                    token,
                    tokenType = "Bearer",
                    user = new { username = user.Username, email = user.Email, role = user.Role },
                }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during login.");
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }
}
