using BlogPlatform.Data.Data;
using BlogPlatform.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace BlogPlatform.Data.Services
{

    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
            await context.Database.EnsureCreatedAsync();

            if (!await context.Roles.AnyAsync())
            {
                var roles = new[]
                {
                new Role { Name = "Admin", Description = "Администратор системы", CreatedAt = DateTime.UtcNow },
                new Role { Name = "Moderator", Description = "Модератор контента", CreatedAt = DateTime.UtcNow },
                new Role { Name = "User", Description = "Обычный пользователь", CreatedAt = DateTime.UtcNow }
            };

                context.Roles.AddRange(roles);
                await context.SaveChangesAsync();
            }

            if (!await context.Users.AnyAsync())
            {
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@blog.com",
                    PasswordHash = "admin123",
                    FullName = "Администратор",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var moderator = new User
                {
                    Username = "moderator",
                    Email = "moderator@blog.com",
                    PasswordHash = "moderator123",
                    FullName = "Модератор",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var user = new User
                {
                    Username = "user",
                    Email = "user@blog.com",
                    PasswordHash = "user123",
                    FullName = "Пользователь",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                context.Users.AddRange(admin, moderator, user);
                await context.SaveChangesAsync();

                var adminRole = await context.Roles.FirstAsync(r => r.Name == "Admin");
                var moderatorRole = await context.Roles.FirstAsync(r => r.Name == "Moderator");
                var userRole = await context.Roles.FirstAsync(r => r.Name == "User");

                context.UserRoles.AddRange(
                    new UserRole { UserId = admin.Id, RoleId = adminRole.Id, AssignedAt = DateTime.UtcNow },
                    new UserRole { UserId = moderator.Id, RoleId = moderatorRole.Id, AssignedAt = DateTime.UtcNow },
                    new UserRole { UserId = user.Id, RoleId = userRole.Id, AssignedAt = DateTime.UtcNow }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}