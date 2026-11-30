using ProductHub.Auth.Api.DTOs;

namespace ProductHub.Auth.Api.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
}