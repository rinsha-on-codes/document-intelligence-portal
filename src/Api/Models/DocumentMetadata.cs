namespace Api.Models;

public class DocumentMetadata
{
    public string id { get; set; } 
    public string fileName { get; set; } 
    public long sizeInBytes { get; set; }
    public DateTime uploadedAt { get; set; }
    public string status { get; set; } 
}