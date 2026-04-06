using System;
using InfinityElectronics.Api.Models;
using InfinityElectronics.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace InfinityElectronics.Api.Data;

public static class DbSeeder
{
     // Seeder kun i Development for admin-bruger klar til test
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var adminUser = new User
        {
            Email = "admin@admin.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Role = UserRole.Admin
        };

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();
    }
}
