using System;
using InfinityElectronics.Api.DTOs.Auth;

namespace InfinityElectronics.Api.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}
