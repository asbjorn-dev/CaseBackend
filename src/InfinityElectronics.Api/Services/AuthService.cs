using System;
using InfinityElectronics.Api.Data;
using InfinityElectronics.Api.DTOs.Auth;
using InfinityElectronics.Api.Interfaces;
using InfinityElectronics.Api.Models;
using Microsoft.EntityFrameworkCore;
using InfinityElectronics.Api.Models.Enums;


namespace InfinityElectronics.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;
    public AuthService(AppDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        // Tjek om email allerede er i brug
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (existingUser != null)
            return null;

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.Staff
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            Token = _tokenService.GenerateToken(user),
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        // Find bruger via email
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        // Returner null hvis bruger ikke findes eller password er forkert
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        return new AuthResponseDto
        {
            Token = _tokenService.GenerateToken(user),
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}
