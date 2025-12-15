using BlogPlatform.Data.DTOs;
using BlogPlatform.Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogPlatform.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet, Authorize(Roles = "Admin,Moderator")]
    public async Task<IActionResult> GetAllUsers() =>
        Ok(await userService.GetAllUsersAsync());

    [HttpGet("{id}"), Authorize]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await userService.GetUserByIdAsync(id);
        return user != null ? Ok(user) : NotFound(new { message = $"User with ID {id} not found" });
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDTO userDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var createdUser = await userService.CreateUserAsync(userDto);
            return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}"), Authorize]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDTO userDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var isAdmin = User.IsInRole("Admin");

        if (currentUserId != id.ToString() && !isAdmin) return Forbid();

        if (!await userService.UserExistsAsync(id))
            return NotFound(new { message = $"User with ID {id} not found" });

        var updatedUser = await userService.UpdateUserAsync(id, userDto);
        return updatedUser != null ? Ok(updatedUser) : NotFound();
    }

    [HttpDelete("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        if (!await userService.UserExistsAsync(id))
            return NotFound(new { message = $"User with ID {id} not found" });

        var result = await userService.DeleteUserAsync(id);
        return result ? Ok(new { message = $"User with ID {id} deleted" }) : BadRequest();
    }

    [HttpGet("profile"), Authorize]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
            return Unauthorized();

        var user = await userService.GetUserByIdAsync(id);
        return user != null ? Ok(user) : NotFound();
    }
}