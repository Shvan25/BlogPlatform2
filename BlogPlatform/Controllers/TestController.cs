using Microsoft.AspNetCore.Mvc;

namespace BlogPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("hello")]
        public IActionResult Hello()
        {
            return Ok(new { message = "Hello from API!", timestamp = DateTime.Now });
        }

        [HttpGet("users")]
        public IActionResult TestUsers()
        {
            return Ok(new
            {
                users = new[]
                {
                    new { id = 1, username = "admin" },
                    new { id = 2, username = "moderator" },
                    new { id = 3, username = "user" }
                }
            });
        }
    }
}