using Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadController : ControllerBase
{
    private readonly IBlobStorageService _blobService;
    private readonly ILogger<UploadController> _logger;

    public UploadController(IBlobStorageService blobService, ILogger<UploadController> logger)
    {
        _blobService = blobService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file was provided.");
        }

        _logger.LogInformation("Received file {FileName}, size {Size} bytes", file.FileName, file.Length);

        using var stream = file.OpenReadStream();
        var storedUrl = await _blobService.UploadFileAsync(file.FileName, stream, file.ContentType);

        return Ok(new
        {
            fileName = file.FileName,
            size = file.Length,
            url = storedUrl
        });
    }
}