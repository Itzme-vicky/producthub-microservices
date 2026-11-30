using Microsoft.EntityFrameworkCore;
using ProductHub.Auth.Api.Entities;

namespace ProductHub.Auth.Api.Data;

public static class DbSeeder
{
    public static async Task SeedUsersAsync(AuthDbContext db, IConfiguration config)
    {
        if (await db.Users.AnyAsync()) return;

        var adminPassword = config["Seed:AdminPassword"];
        var userPassword = config["Seed:UserPassword"];
        if (string.IsNullOrWhiteSpace(adminPassword) || string.IsNullOrWhiteSpace(userPassword)) return;

        db.Users.AddRange(
            new User { Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword), Role = "Admin" },
            new User { Username = "user", PasswordHash = BCrypt.Net.BCrypt.HashPassword(userPassword), Role = "User" });

        await db.SaveChangesAsync();
    }
}