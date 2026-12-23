// Controllers/AdminController.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("admin")]
[Authorize(Roles = "admin")]
public class AdminController : ControllerBase
{
    [HttpGet("dashboard")]
    public IActionResult Dashboard()
    {
        return Ok(
            new
            {
                message = "Welcome to the admin dashboard.",
                username = User.Identity?.Name,
                role = User.FindFirstValue(ClaimTypes.Role),
            }
        );
    }
}
