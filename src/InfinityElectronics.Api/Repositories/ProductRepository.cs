using System;
using InfinityElectronics.Api.Data;
using InfinityElectronics.Api.Interfaces;
using InfinityElectronics.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace InfinityElectronics.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(string? search, int? categoryId, int page, int pageSize)
    {
        // Starter som IQueryable så filtre tilføjes til SQL og ikke i C# memory (performance)
        var query = _context.Products
            .Include(p => p.Category) // henter relateret category med JOIN
            .AsQueryable();

        // Tilføjer WHERE filters til SQL hvis de er angivet
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Title.Contains(search)); 

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        // Oversættes til SQL LIMIT/OFFSET for pagination
        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<int> GetTotalCountAsync(string? search, int? categoryId)
    {
        // bruges til pagination metadata i response
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Title.Contains(search));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        // Oversætter til SQL COUNT(*) og return kun count
        return await query.CountAsync();
    }

}
