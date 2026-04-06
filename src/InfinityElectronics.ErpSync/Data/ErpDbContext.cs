using System;
using Microsoft.EntityFrameworkCore;
using InfinityElectronics.Shared.Models;

namespace InfinityElectronics.ErpSync.Data;

// Separat DbContext for ErpSync der skriver til samme SQLite fil som Api
// Api ejer migrations. ErpSync bruger eksisterende schema
public class ErpDbContext(DbContextOptions<ErpDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
}
