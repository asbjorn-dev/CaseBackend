using System;
using InfinityElectronics.Api.Models;
using InfinityElectronics.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace InfinityElectronics.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Unik index på ErpId for perfomance når ErpSync skal UPSERT (undgår fuld table scan ved hver import + duplication)
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.ErpId)
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.ErpId)
            .IsUnique();

        // Sætter Category som nullable FK på products (håndtere dataconflicts fra erp med categoryId = null)
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category) // et product har en category
            .WithMany(c => c.Products) // en category har mange products
            .HasForeignKey(p => p.CategoryId)
            .IsRequired(false); //nullable

        // unik identifier på email til users
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
