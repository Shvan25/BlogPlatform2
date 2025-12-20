using BlogPlatform.Data.DTOs;
using BlogPlatform.Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlogPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;

        public AuthApiController(IUserService userService, IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            Console.WriteLine($"=== LOGIN ATTEMPT: {loginDto.Username} ===");

            var isAuthenticated = await _userService.AuthenticateAsync(loginDto.Username, loginDto.Password);
            if (!isAuthenticated)
            {
                Console.WriteLine("Authentication failed");
                return Unauthorized(new { message = "Invalid username or password" });
            }

            var user = await _userService.GetUserByUsernameAsync(loginDto.Username);
            if (user == null)
            {
                Console.WriteLine("User not found");
                return Unauthorized(new { message = "User not found" });
            }

            Console.WriteLine($"User found: {user.Username} (ID: {user.Id})");

            // Получаем роли пользователя
            var roles = await _userService.GetUserRolesAsync(user.Id);
            Console.WriteLine($"User roles: {string.Join(", ", roles)}");

            // ДЛЯ ОТЛАДКИ: если ролей нет, добавляем их принудительно
            if (!roles.Any())
            {
                Console.WriteLine("WARNING: No roles found! Adding default roles for debugging...");

                // Проверяем какие роли есть в базе
                //var allRoles = await context.Roles.ToListAsync();
                //Console.WriteLine($"Available roles in DB: {string.Join(", ", allRoles.Select(r => r.Name))}");

                // Для пользователя admin добавляем роли принудительно
                if (user.Username == "admin")
                {
                    roles = new List<string> { "Admin", "Moderator", "User" };
                    Console.WriteLine($"Forced roles for admin: {string.Join(", ", roles)}");
                }
                else if (user.Username == "moderator")
                {
                    roles = new List<string> { "Moderator", "User" };
                }
                else
                {
                    roles = new List<string> { "User" };
                }
            }

            var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Name, user.Username),
        new(ClaimTypes.Email, user.Email),
        new("fullname", user.FullName)
    };

            // Добавляем роли MULTIPLE способами для надежности
            Console.WriteLine("Adding roles to claims:");
            foreach (var role in roles)
            {
                Console.WriteLine($"  - {role}");

                // Способ 1: Стандартный
                claims.Add(new Claim(ClaimTypes.Role, role));

                // Способ 2: Альтернативный ключ
                claims.Add(new Claim("role", role));

                // Способ 3: Еще один альтернативный ключ
                claims.Add(new Claim("Role", role));

                // Способ 4: Microsoft стандарт
                claims.Add(new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", role));
            }

            Console.WriteLine($"Total claims: {claims.Count}");
            Console.WriteLine("=== LOGIN COMPLETE ===");

            var token = GenerateJwtToken(claims);

            return Ok(new AuthResponseDTO(token, user, roles, DateTime.UtcNow.AddHours(1)));
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateUserDTO userDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var createdUser = await _userService.CreateUserAsync(userDto);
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
                _configuration["Jwt:Key"] ?? "super_secret_key_1234567890!@#$%^&*()"));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "BlogPlatform",
                audience: _configuration["Jwt:Audience"] ?? "BlogPlatformUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        [HttpGet("validate")]
        [Authorize]
        public IActionResult ValidateToken()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

            return Ok(new
            {
                message = "Token is valid",
                userId = userId,
                username = username,
                roles = roles,
                isValid = true
            });
        }
    }
}