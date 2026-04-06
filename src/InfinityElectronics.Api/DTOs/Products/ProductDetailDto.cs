using System;

namespace InfinityElectronics.Api.DTOs.Products;

// Fuld DTO til product detail pages siden som inkluderer alle felter
public class ProductDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? CategoryName { get; set; }
    public DateTime LastSyncedAt { get; set; }
}
