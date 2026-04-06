using System;

namespace InfinityElectronics.Api.DTOs.Products;

// Lettere DTO til produktliste uden den lange description (tænker ik den behøves til PLP?)
public class ProductListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public string? CategoryName { get; set; }
}

