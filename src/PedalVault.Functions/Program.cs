using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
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

builder.Services.AddSingleton(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connectionString = configuration["PedalVaultStorage"]
        ?? throw new InvalidOperationException("Configuration value 'PedalVaultStorage' is required.");

    return new BlobServiceClient(connectionString);
});

builder.Services.AddSingleton(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var containerName = configuration["PedalPhotoContainerName"] ?? "pedal-photos";

    var serviceClient = sp.GetRequiredService<BlobServiceClient>();
    var containerClient = serviceClient.GetBlobContainerClient(containerName);
    containerClient.CreateIfNotExists(PublicAccessType.None);

    return containerClient;
});

builder.Services.AddSingleton<IBlobPhotoRepository, BlobPhotoRepository>();
builder.Services.AddSingleton<IPedalPhotoService, PedalPhotoService>();

builder.Build().Run();
