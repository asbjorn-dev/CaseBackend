using System;

namespace InfinityElectronics.Shared.Models;

// intern domain model
public class Category
{
    public int Id { get; set; }
    public required string ErpId { get; set; } // ERP systemets egen identifier/PK f.eks. "cat-01"

    public required string Name { get; set; }
    public required string Description { get; set; }

    // Navigation property - én kategori har mange produkter
    public ICollection<Product> Products { get; set; } = [];
}
