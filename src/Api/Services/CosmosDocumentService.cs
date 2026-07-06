using Microsoft.Azure.Cosmos;
using Api.Models;

namespace Api.Services;

public interface ICosmosDocumentService
{
    Task<IEnumerable<DocumentMetadata>> GetAllDocumentsAsync();
}

public class CosmosDocumentService : ICosmosDocumentService
{
    private readonly Container _container;

    public CosmosDocumentService(IConfiguration config)
    {
        var connectionString = config["CosmosDb:ConnectionString"]
            ?? throw new InvalidOperationException("CosmosDb:ConnectionString is not configured.");
        var databaseName = config["CosmosDb:DatabaseName"] ?? "DocIntelDb";
        var containerName = config["CosmosDb:ContainerName"] ?? "Documents";

        var cosmosClient = new CosmosClient(connectionString);
        _container = cosmosClient.GetContainer(databaseName, containerName);
    }

    public async Task<IEnumerable<DocumentMetadata>> GetAllDocumentsAsync()
    {
        var query = _container.GetItemQueryIterator<DocumentMetadata>("SELECT * FROM c");
        var results = new List<DocumentMetadata>();

        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync();
            results.AddRange(response);
        }

        return results;
    }
}