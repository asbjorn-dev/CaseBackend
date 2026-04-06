using System;

namespace InfinityElectronics.ErpSync.DTOs;

// ERps domain model. Mapper direkte fra ERP strukturen/model
public class ErpProductDto
{
    public required string Id { get; set; }
    public required string Title { get; set; }
    public decimal Price { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; } // ERP kategori-id f.eks. "cat-01"
    public string? Image { get; set; }
}
