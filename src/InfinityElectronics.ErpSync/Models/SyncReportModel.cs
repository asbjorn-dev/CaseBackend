using System;

namespace InfinityElectronics.ErpSync.Models;

public class SyncReportModel
{
    // Tidspunkt for sync
    public DateTimeOffset SyncedAt { get; set; } = DateTimeOffset.UtcNow;
    
    // Lister over problemer fundet under sync
    public List<SyncIssue> CategoryIssues { get; } = [];
    public List<SyncIssue> ProductIssues { get; } = [];
}

