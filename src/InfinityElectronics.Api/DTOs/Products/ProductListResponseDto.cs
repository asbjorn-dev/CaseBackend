using System;

namespace InfinityElectronics.Api.DTOs.Products;

// Wrapper der returnerer produktlisten + pagination metadata
public class ProductListResponseDto
{
    public IEnumerable<ProductListItemDto> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    // Udregnes automatisk baseret på total og pagesize
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
