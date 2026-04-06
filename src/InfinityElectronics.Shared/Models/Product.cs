using System;

namespace InfinityElectronics.Shared.Models;

// intern domain model
public class Product
{
    public int Id { get; set; }

    // ERP systemets egen identifier/PK f.eks. "el-01"
    public required string ErpId { get; set; }

    public required string Title { get; set; }
    public decimal Price { get; set; }
    public required string Description { get; set; }
    public string? ImageUrl { get; set; }
    public int? CategoryId { get; set; } // Nullable FK hvis ERP sender et ukendt kategori id sætter vi null senere
    public Category? Category { get; set; }
    public DateTime LastSyncedAt { get; set; } // tracker hvornår data sidst kom fra ERP
}
