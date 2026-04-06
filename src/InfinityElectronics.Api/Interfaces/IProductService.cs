using System;
using InfinityElectronics.Api.DTOs.Products;

namespace InfinityElectronics.Api.Interfaces;

public interface IProductService
{
    Task<ProductListResponseDto> GetAllAsync(string? search, int? categoryId, int page, int pageSize);
    Task<ProductDetailDto?> GetByIdAsync(int id);
}
