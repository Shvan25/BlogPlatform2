using BlogPlatform.Data.DTOs;
using BlogPlatform.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlogPlatform.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IUserService userService, IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var isAuthenticated = await userService.AuthenticateAsync(loginDto.Username, loginDto.Password);
        if (!isAuthenticated) return Unauthorized(new { message = "Invalid username or password" });

        var user = await userService.GetUserByUsernameAsync(loginDto.Username);
        if (user == null) return Unauthorized(new { message = "User not found" });

        var roles = await userService.GetUserRolesAsync(user.Id);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new("fullname", user.FullName)
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var token = GenerateJwtToken(claims);

        return Ok(new AuthResponseDTO(token, user, roles, DateTime.UtcNow.AddHours(1)));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateUserDTO userDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var createdUser = await userService.CreateUserAsync(userDto);
            var loginDto = new LoginDTO(userDto.Username, userDto.Password);
            return await Login(loginDto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private string GenerateJwtToken(List<Claim> claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            configuration["Jwt:Key"] ?? "super_secret_key_1234567890!@#$%^&*()"));

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"] ?? "BlogPlatform",
            audience: configuration["Jwt:Audience"] ?? "BlogPlatformUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}