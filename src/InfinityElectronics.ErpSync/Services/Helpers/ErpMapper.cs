using System;
using InfinityElectronics.ErpSync.DTOs;
using InfinityElectronics.Shared.Models;

namespace InfinityElectronics.ErpSync.Services.Helpers;

// Ansvarlig for at oversætte ERP's dataformat til vores domain modeller (ACL)
// static grundet ingen state og ingen DI (indeholder kun input/output metoder)
public static class ErpMapper
{
    // opretter en ny Category fra ERP data
    public static Category ToCategory(ErpCategoryDto dto) => new Category()
    {
        ErpId = dto.Id,
        Name = dto.Name,
        Description = dto.Description
    };

    // Opretter et nyt product fra ERP data + vores interne kategori int id
    public static Product ToProduct(ErpProductDto dto, int? categoryId) => new Product()
    {
        ErpId = dto.Id,
        Title = dto.Title,
        Price = dto.Price,
        Description = dto.Description,
        ImageUrl = dto.Image,
        CategoryId = categoryId,
        LastSyncedAt = DateTime.UtcNow
    };

    // Opdaterer kun felter der faktisk har ændret sig
    public static void UpdateCategory(Category existing, ErpCategoryDto dto)
    {
        if (existing.Name != dto.Name)
            existing.Name = dto.Name;

        if (existing.Description != dto.Description)
            existing.Description = dto.Description;
    }

    public static void UpdateProduct(Product existing, ErpProductDto dto, int? categoryId)
    {
        if (existing.Title != dto.Title)
            existing.Title = dto.Title;

        if (existing.Price != dto.Price)
            existing.Price = dto.Price;

        if (existing.Description != dto.Description)
            existing.Description = dto.Description;

        if (existing.ImageUrl != dto.Image)
            existing.ImageUrl = dto.Image;

        if (existing.CategoryId != categoryId)
            existing.CategoryId = categoryId;

        existing.LastSyncedAt = DateTime.UtcNow;
    }

}
