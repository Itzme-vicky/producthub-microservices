using Microsoft.EntityFrameworkCore;
using ProductHub.Auth.Api.Data;
using ProductHub.Auth.Api.Entities;

namespace ProductHub.Auth.Api.Repositories;

public class UserRepository(AuthDbContext db) : IUserRepository
{
    public async Task<User?> GetByUsernameAsync(string username) =>
        await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username);
}