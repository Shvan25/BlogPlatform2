using System;
using System.Collections.Generic;

namespace BlogPlatform.Data.DTOs
{
    public record UserDTO(
    int Id,
    string Username,
    string Email,
    string FullName,
    string AvatarUrl,
    string Bio,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<string> Roles);

    public record CreateUserDTO(
        string Username,
        string Email,
        string Password,
        string FullName);

    public record UpdateUserDTO(
        string? FullName,
        string? AvatarUrl,
        string? Bio,
        bool? IsActive);

    public record LoginDTO(
        string Username,
        string Password);

    public record AuthResponseDTO(
        string Token,
        UserDTO User,
        List<string> Roles,
        DateTime ExpiresAt);
}