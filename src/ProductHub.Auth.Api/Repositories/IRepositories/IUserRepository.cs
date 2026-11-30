using ProductHub.Auth.Api.Entities;

namespace ProductHub.Auth.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
}