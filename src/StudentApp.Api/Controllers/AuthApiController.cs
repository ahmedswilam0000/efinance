using System.Security.Cryptography;
using System.Text;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StudentApp.Api.Configuration;
using StudentApp.Api.Models;
using StudentApp.Api.Services;

namespace StudentApp.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Produces("application/json")]
public class AuthApiController : ControllerBase
{
    private readonly AdminCredentialsOptions _adminCredentials;
    private readonly JwtTokenService _tokenService;

    public AuthApiController(IOptions<AdminCredentialsOptions> adminCredentials, JwtTokenService tokenService)
    {
        _adminCredentials = adminCredentials.Value;
        _tokenService = tokenService;
    }

    /// <summary>Authenticates against the configured admin account and issues a JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!IsValidAdmin(request.Username, request.Password))
            return Unauthorized(new { message = "Invalid username or password." });

        var (token, expiresAtUtc) = _tokenService.CreateToken(request.Username);
        return Ok(new { token, expiresAtUtc });
    }

    private bool IsValidAdmin(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return false;

        var usernameMatches = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(username),
            Encoding.UTF8.GetBytes(_adminCredentials.Username));

        var passwordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        var passwordMatches = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(passwordHash),
            Encoding.UTF8.GetBytes(_adminCredentials.PasswordHash));

        return usernameMatches && passwordMatches;
    }
}
