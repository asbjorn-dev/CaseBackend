using System;

namespace InfinityElectronics.ErpSync.Interfaces;

public interface IErpSyncService
{
    Task SyncAsync(CancellationToken ct);
}
