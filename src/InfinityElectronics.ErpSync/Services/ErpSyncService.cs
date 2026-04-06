using InfinityElectronics.ErpSync.Data;
using InfinityElectronics.ErpSync.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using InfinityElectronics.ErpSync.Models;
using InfinityElectronics.ErpSync.Interfaces;
using InfinityElectronics.ErpSync.Services.Helpers;

namespace InfinityElectronics.ErpSync.Services;

public class ErpSyncService : IErpSyncService
{
     private readonly ErpDbContext _ErpDbContext;
    private readonly HttpClient _httpClient;
    private readonly ILogger<ErpSyncService> _logger;
    private readonly IConfiguration _configuration;

    public ErpSyncService(ErpDbContext ErpDbcontext, HttpClient httpClient, ILogger<ErpSyncService> logger, IConfiguration configuration)
    {
        _ErpDbContext = ErpDbcontext;
        _httpClient = httpClient;
        _logger = logger;
        _configuration = configuration;
    }


    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public async Task SyncAsync(CancellationToken ct)
    {
        _logger.LogInformation("ERP sync started at {Time}", DateTimeOffset.UtcNow);

        // Opret rapport der samler issues undervejs
        var report = new SyncReportModel();

        // Kategorier sync først da produkter har FK til kategorier
        await SyncCategoriesAsync(report, ct);
        await SyncProductsAsync(report, ct);

        // Gem rapport til JSON fil så man kan se hvad der skete
        await WriteSyncReportAsync(report);

        _logger.LogInformation("ERP sync completed at {Time}", DateTimeOffset.UtcNow);
    }


    private async Task SyncCategoriesAsync(SyncReportModel report, CancellationToken ct)
    {
        // henter JSON fra ERP som string via httpclient og Deserializer til liste af erpCategoryDto
        var json = await _httpClient.GetStringAsync(_configuration["ErpSettings:CategoriesUrl"]!, ct);
        var erpCategories = JsonSerializer.Deserialize<List<ErpCategoryDto>>(json, JsonOptions) ?? [];

        foreach (var dto in erpCategories)
        {
            try 
            {
                // Til rapport. Valider at nødvendige felter er til stede
                if (string.IsNullOrWhiteSpace(dto.Name))
                    report.CategoryIssues.Add(new SyncIssue
                    {
                        ErpId = dto.Id,
                        Severity = "warning",
                        Field = "Name",
                        Reason = "Navn er tomt eller null"
                    });

                // slår op i DB på ErpId --> returnerer null hvis kategorien ikke eksisterer endnu
                var existing = await _ErpDbContext.Categories
                    .FirstOrDefaultAsync(c => c.ErpId == dto.Id, ct);

                if (existing is null) // Nyt category fra ERP --> opret det
                    _ErpDbContext.Categories.Add(ErpMapper.ToCategory(dto));
                else
                    ErpMapper.UpdateCategory(existing, dto); // EF Core change tracker kan se enkelte attributer der er blevet ændret og update kun dem selv

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fejl ved sync af kategori {ErpId}. Springer over.", dto.Id);
                report.CategoryIssues.Add(new SyncIssue
                {
                    ErpId = dto.Id,
                    Severity = "error",
                    Field = "unknown",
                    Reason = ex.Message
                });
            }
        }

        await _ErpDbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Synced {Count} categories", erpCategories.Count);
    }

    private async Task SyncProductsAsync(SyncReportModel report, CancellationToken ct)
    {
        // henter JSON fra ERP som string via httpclient og Deserializer til liste af ErpProductDto
        var json = await _httpClient.GetStringAsync(_configuration["ErpSettings:ProductsUrl"]!, ct);
        var erpProducts = JsonSerializer.Deserialize<List<ErpProductDto>>(json, JsonOptions) ?? [];

        // Tjekker om der allerede findes object i DB (lookup på ErpId)
        foreach (var dto in erpProducts)
        {
            try 
            {
               // Valider felter og tilføj warnings til rapport
                if (string.IsNullOrWhiteSpace(dto.Title))
                    report.ProductIssues.Add(new SyncIssue { ErpId = dto.Id, Severity = "warning", Field = "Title", Reason = "Titel er tom eller null" });

                if (string.IsNullOrWhiteSpace(dto.Description))
                    report.ProductIssues.Add(new SyncIssue { ErpId = dto.Id, Severity = "warning", Field = "Description", Reason = "Beskrivelse er tom eller null" });

                if (dto.Price <= 0)
                    report.ProductIssues.Add(new SyncIssue { ErpId = dto.Id, Severity = "warning", Field = "Price", Reason = $"Ugyldig pris: {dto.Price}" });
                
                // products har FK på categories. Slår category op via ErpId
                var category = await _ErpDbContext.Categories
                    .FirstOrDefaultAsync(c => c.ErpId == dto.Category, ct);
            
                if (category is null)
                {
                    _logger.LogWarning("Product '{ErpId}' har ukendt kategori '{CategoryErpId}'. Sættes til null.", dto.Id, dto.Category);
                    report.ProductIssues.Add(new SyncIssue
                    {
                        ErpId = dto.Id,
                        Severity = "warning",
                        Field = "Category",
                        Reason = $"Ukendt kategori id '{dto.Category}' fra ERP. Sat til null"
                    });
                }

                // tjek om produkt allerede eksister (lookup på ErpId)
                var existing = await _ErpDbContext.Products
                    .FirstOrDefaultAsync(p => p.ErpId == dto.Id, ct);

                if (existing is null) // Nyt produkt fra ERP --> opret det
                    _ErpDbContext.Products.Add(ErpMapper.ToProduct(dto, category?.Id));
                else
                    ErpMapper.UpdateProduct(existing, dto, category?.Id);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fejl ved sync af produkt '{ErpId}'. Springer over.", dto.Id);
                report.ProductIssues.Add(new SyncIssue
                {
                    ErpId = dto.Id,
                    Severity = "error",
                    Field = "unknown",
                    Reason = ex.Message
                });
            }
        }

        await _ErpDbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Synced {Count} products", erpProducts.Count);
    }

    private async Task WriteSyncReportAsync(SyncReportModel report)
    {
        // gemmer rapport efter import
        var reportsDir = Path.Combine(Directory.GetCurrentDirectory(), "sync-reports");
        Directory.CreateDirectory(reportsDir);

        var fileName = $"sync-{report.SyncedAt:yyyy-MM-dd_HH-mm-ss}.json";
        var filePath = Path.Combine(reportsDir, fileName);

        var json = JsonSerializer.Serialize(report, JsonOptions);
        await File.WriteAllTextAsync(filePath, json);

        _logger.LogInformation("Sync rapport gemt: {FilePath}", filePath);
    }

}
