using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace IdentityService.Controllers;

/// <summary>Handles user authentication and JWT token issuance.</summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(IConfiguration config) : ControllerBase
{
    // Hard-coded demo users — replace with a real user store in production
    private static readonly Dictionary<string, (string Password, string Role)> Users = new()
    {
        ["admin@example.com"] = ("admin123", "Admin"),
        ["user@example.com"]  = ("user123",  "User")
    };

    /// <summary>Authenticates a user and returns a signed JWT token.</summary>
    /// <param name="request">Login credentials containing email and password.</param>
    /// <returns>A JWT token and the user's role on success.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!Users.TryGetValue(request.Email, out var entry) || entry.Password != request.Password)
            return Unauthorized(new { message = "Invalid credentials." });

        var token = GenerateToken(request.Email, entry.Role);
        return Ok(new LoginResponse { Token = token, Role = entry.Role });
    }

    private string GenerateToken(string email, string role)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(config["Jwt:Key"] ?? "super-secret-key-change-in-prod-32chars!"));

        var claims = new[]
        {
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"] ?? "identity-service",
            audience: config["Jwt:Audience"] ?? "microservices",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

/// <summary>Login credentials.</summary>
public class LoginRequest
{
    /// <summary>Registered email address.</summary>
    public string Email { get; set; } = "";

    /// <summary>Account password.</summary>
    public string Password { get; set; } = "";
}

/// <summary>Successful login response.</summary>
public class LoginResponse
{
    /// <summary>Signed JWT token to use in the Authorization header.</summary>
    public string Token { get; set; } = "";

    /// <summary>Role assigned to the authenticated user (Admin or User).</summary>
    public string Role { get; set; } = "";
}
