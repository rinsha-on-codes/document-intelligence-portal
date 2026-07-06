using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Functions;

public class ProcessDocumentFunction
{
    private readonly ILogger<ProcessDocumentFunction> _logger;
    private readonly CosmosClient _cosmosClient;

    public ProcessDocumentFunction(ILogger<ProcessDocumentFunction> logger, IConfiguration config)
    {
        _logger = logger;

        var cosmosConnectionString = config["CosmosDbConnection"]
            ?? throw new InvalidOperationException("CosmosDbConnection is not configured.");

        _cosmosClient = new CosmosClient(cosmosConnectionString);
    }

    [Function(nameof(ProcessDocumentFunction))]
    public async Task Run([BlobTrigger("documents/{name}", Connection = "AzureWebJobsStorage")] Stream stream, string name)
    {
        _logger.LogInformation("Processing blob: {name}, size: {size} bytes", name, stream.Length);

        var container = _cosmosClient.GetContainer("DocIntelDb", "Documents");

        var documentMetadata = new
        {
            id = Guid.NewGuid().ToString(),
            fileName = name,
            sizeInBytes = stream.Length,
            uploadedAt = DateTime.UtcNow,
            status = "Processed"
        };

        await container.CreateItemAsync(documentMetadata, new PartitionKey(documentMetadata.status));

        _logger.LogInformation("Metadata saved to Cosmos DB for {name}", name);
    }
}