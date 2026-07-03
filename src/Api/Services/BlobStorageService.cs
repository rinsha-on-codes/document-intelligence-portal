using Azure.Storage.Blobs;

namespace Api.Services;

public interface IBlobStorageService
{
    Task<string> UploadFileAsync(string fileName, Stream content, string contentType);
}

public class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;

    public BlobStorageService(IConfiguration config)
    {
        var connectionString = config["Storage:ConnectionString"]
            ?? throw new InvalidOperationException("Storage:ConnectionString is not configured.");

        _blobServiceClient = new BlobServiceClient(connectionString);
        _containerName = config["Storage:ContainerName"] ?? "documents";
    }

    public async Task<string> UploadFileAsync(string fileName, Stream content, string contentType)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        await containerClient.CreateIfNotExistsAsync();

        var blobClient = containerClient.GetBlobClient(fileName);
        await blobClient.UploadAsync(content, overwrite: true);

        return blobClient.Uri.ToString();
    }
}