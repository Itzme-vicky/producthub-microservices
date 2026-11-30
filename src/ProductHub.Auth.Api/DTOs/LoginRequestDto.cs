using System.ComponentModel.DataAnnotations;

namespace ProductHub.Auth.Api.DTOs;

public class LoginRequestDto
{
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Password { get; set; } = string.Empty;
}