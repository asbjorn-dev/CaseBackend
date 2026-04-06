using System;

namespace InfinityElectronics.ErpSync.Models;

public class SyncIssue
{
    public string ErpId { get; set; } = "";
    public string Severity { get; set; } = ""; // "warning" eller "error"
    public string Field { get; set; } = ""; // hvilket felt problemet er på
    public string Reason { get; set; } = "";  
}
