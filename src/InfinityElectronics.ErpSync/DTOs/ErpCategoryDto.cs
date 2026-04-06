using System;

namespace InfinityElectronics.ErpSync.DTOs;

// ERP's domain model.Mapper direkte fra ERP strukturen/modellen
public class ErpCategoryDto
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
}
