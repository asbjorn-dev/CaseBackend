using System;
using InfinityElectronics.Api.DTOs.Products;
using InfinityElectronics.Shared.Models;

namespace InfinityElectronics.Api.Services.Helpers;


// Oversætter domain models til DTOs der sendes til frontend
public static class ProductMapper
{
    public static ProductDetailDto ToDetailDto(Product product) => new ProductDetailDto()
    {
        Id = product.Id,
        Title = product.Title,
        Price = product.Price,
        Description = product.Description,
        ImageUrl = product.ImageUrl,
        CategoryName = product.Category?.Name,
        LastSyncedAt = product.LastSyncedAt
    };

    public static ProductListItemDto ToListItemDto(Product product) => new ProductListItemDto()
    {
        Id = product.Id,
        Title = product.Title,
        Price = product.Price,
        ImageUrl = product.ImageUrl,
        CategoryName = product.Category?.Name
    };
}
