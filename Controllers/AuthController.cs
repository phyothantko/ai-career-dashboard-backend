using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;

    public AuthController(IJwtService jwtService)
    {
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    [AllowAnonymous] // public endpoint
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            return BadRequest("Invalid username");
        if (request.Username != "adminuser" || request.Password != "adminpassword")
            return Unauthorized("Username and Password are invalid");

        var token = _jwtService.GenerateToken(request.Username);
        return Ok(new { token });
    }
}