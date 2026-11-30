using ProductHub.Auth.Api.DTOs;
using ProductHub.Auth.Api.Exceptions;
using ProductHub.Auth.Api.Repositories;

namespace ProductHub.Auth.Api.Services;

public class AuthService(IUserRepository users, ITokenService tokens) : IAuthService
{
    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await users.GetByUsernameAsync(dto.Username.Trim());

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid username or password.");

        var (token, expiresAtUtc) = tokens.CreateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            Username = user.Username,
            Role = user.Role
        };
    }
}