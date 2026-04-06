using System;
using InfinityElectronics.Shared.Models;

namespace InfinityElectronics.Api.Interfaces;


public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(string? search, int? categoryId, int page, int pageSize);
    Task<Product?> GetByIdAsync(int id);
    
    //til pagination metadata
    Task<int> GetTotalCountAsync(string? search, int? categoryId);
}
