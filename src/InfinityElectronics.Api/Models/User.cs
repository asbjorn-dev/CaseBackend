using System;
using InfinityElectronics.Api.Models.Enums;

namespace InfinityElectronics.Api.Models;

public class User
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; set; } = UserRole.Staff;
}
