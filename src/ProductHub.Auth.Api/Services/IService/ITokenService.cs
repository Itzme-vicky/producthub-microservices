using ProductHub.Auth.Api.Entities;

namespace ProductHub.Auth.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}