using InfinityElectronics.ErpSync.Interfaces;

namespace InfinityElectronics.ErpSync;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    // Synkroniserer med ERP en gang i døgnet
    private static readonly TimeSpan SyncInterval = TimeSpan.FromHours(24);

    public Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Kør sync med det samme ved opstart fremfor at vente 24 timer
        await RunSyncAsync(stoppingToken);

        // Herefter kør en gang hver 24. time
        using var timer = new PeriodicTimer(SyncInterval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunSyncAsync(stoppingToken);
        }
    }

    private async Task RunSyncAsync(CancellationToken ct)
    {
        // Nyt scope per sync da ErpSyncService er Scoped (lever kun pr. request) men Worker er Singleton (lever hele app levetid)
        using var scope = _scopeFactory.CreateScope();
        var syncService = scope.ServiceProvider.GetRequiredService<IErpSyncService>();

        try
        {
            await syncService.SyncAsync(ct);
        }
        catch (Exception ex)
        {
            // En fejlet sync crasher ikke servicen. Den logger og forsøger igen næste interval
            _logger.LogError(ex, "ERP sync fejlede. Forsøger igen om {Hours} timer.", SyncInterval.Hours);
        }
    }
}