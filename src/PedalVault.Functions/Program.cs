using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PedalVault.Functions.Services;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services.AddSingleton(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connectionString = configuration["PedalVaultStorage"]
        ?? throw new InvalidOperationException("Configuration value 'PedalVaultStorage' is required.");

    return new TableServiceClient(connectionString);
});

builder.Services.AddSingleton(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var tableName = configuration["PedalTableName"] ?? "Pedals";

    var serviceClient = sp.GetRequiredService<TableServiceClient>();
    var tableClient = serviceClient.GetTableClient(tableName);
    tableClient.CreateIfNotExists();

    return tableClient;
});

builder.Services.AddSingleton<IPedalRepository, TablePedalRepository>();
builder.Services.AddSingleton<IPedalService, PedalService>();

builder.Build().Run();
