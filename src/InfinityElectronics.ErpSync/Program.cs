using InfinityElectronics.ErpSync;
using InfinityElectronics.ErpSync.Data;
using InfinityElectronics.ErpSync.Interfaces;
using InfinityElectronics.ErpSync.Services;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// Deler samme SQLite database som Api - Api ejer migrations dog
builder.Services.AddDbContext<ErpDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// HttpClient til HTTP kald mod ERP's endpoints
builder.Services.AddHttpClient<ErpSyncService>();

// interfaces
builder.Services.AddScoped<IErpSyncService, ErpSyncService>();

// Worker kører som hosted background service
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();