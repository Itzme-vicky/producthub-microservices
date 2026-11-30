using Microsoft.AspNetCore.Mvc;
using ProductHub.Auth.Api.DTOs;
using ProductHub.Auth.Api.Services;

namespace ProductHub.Auth.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService service) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto dto) =>
        Ok(await service.LoginAsync(dto));
}