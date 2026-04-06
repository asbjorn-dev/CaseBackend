using System;
using InfinityElectronics.Api.DTOs.Products;
using InfinityElectronics.Api.Interfaces;
using InfinityElectronics.Api.Services.Helpers;


namespace InfinityElectronics.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }


    public async Task<ProductListResponseDto> GetAllAsync(string? search, int? categoryId, int page, int pageSize)
    {
        // TODO: Tjek cache her før DB kald og lav cache invalidation og gem i cache til sidst

        var products = await _productRepository.GetAllAsync(search, categoryId, page, pageSize);
        var totalCount = await _productRepository.GetTotalCountAsync(search, categoryId);

        var result = new ProductListResponseDto
        {
            Items = products.Select(ProductMapper.ToListItemDto),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return result;
    } 

    public async Task<ProductDetailDto?> GetByIdAsync(int id)
    {
        // TODO: cache her ligesom GetAllAsync()

        var product = await _productRepository.GetByIdAsync(id);

        if (product is null)
            return null;

        return ProductMapper.ToDetailDto(product);
    }
}
