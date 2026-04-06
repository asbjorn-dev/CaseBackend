using System;
using InfinityElectronics.Api.Interfaces;
using InfinityElectronics.Api.Data;
using InfinityElectronics.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace InfinityElectronics.Api.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;
    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories
            .Include(c => c.Products) // henter tilhørende produkter med JOIN
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

}
