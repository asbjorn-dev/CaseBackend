using InfinityElectronics.Api.DTOs.Auth;
using InfinityElectronics.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InfinityElectronics.Api.Controllers
{

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);

        // AuthService returnerer null hvis email allerede er i brug
        if (result is null)
            return Conflict("Email is already in use.");

        return Ok(result);
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);

        // AuthService returnerer null hvis email ikke findes eller password er forkert
        if (result is null)
            return Unauthorized("Wrong Email or password.");

        return Ok(result);
    }        
}
}
