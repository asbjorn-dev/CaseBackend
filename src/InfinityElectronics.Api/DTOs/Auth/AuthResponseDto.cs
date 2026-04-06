using System;

namespace InfinityElectronics.Api.DTOs.Auth;

// Returneres efter login og register og indeholder JWT token
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
