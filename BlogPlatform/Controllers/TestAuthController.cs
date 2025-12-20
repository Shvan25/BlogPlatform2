using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BlogPlatform.Controllers
{
    [Route("api/test")]
    [ApiController]
    public class TestAuthController : ControllerBase
    {
        [HttpGet("auth")]
        [Authorize]
        public IActionResult TestAuth()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var fullName = User.FindFirst("fullname")?.Value;
            var roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

            return Ok(new
            {
                isAuthenticated = User.Identity?.IsAuthenticated ?? false,
                userId = userId,
                username = username,
                email = email,
                fullName = fullName,
                roles = roles,
                claims = User.Claims.Select(c => new {
                    type = c.Type,
                    value = c.Value,
                    issuer = c.Issuer
                })
            });
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public IActionResult TestAdmin()
        {
            return Ok(new
            {
                message = "Вы администратор!",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("moderator")]
        [Authorize(Roles = "Moderator")]
        public IActionResult TestModerator()
        {
            return Ok(new
            {
                message = "Вы модератор!",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("public")]
        [AllowAnonymous]
        public IActionResult PublicTest()
        {
            return Ok(new
            {
                message = "Это публичный эндпоинт",
                timestamp = DateTime.UtcNow,
                serverTime = DateTime.Now
            });
        }
    }
}