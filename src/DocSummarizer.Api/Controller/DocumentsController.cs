using DocSummarizer.Core.Documents;
using Microsoft.AspNetCore.Mvc;

namespace DocSummarizer.Api.Controllers;

[ApiController]
[Route("api/documents")]
public sealed class DocumentsController(IDocumentService documents) : ControllerBase
{
    private const long MaxFileBytes = 20 * 1024 * 1024; // 20 MB

    /// <summary>Upload a PDF. Saves the file, extracts the text of each page and stores it.</summary>
    [HttpPost]
    [RequestSizeLimit(MaxFileBytes)]//Limits the HTTP request body size for this endpoint.
    public async Task<IActionResult> Upload(
        IFormFile file,
        [FromForm] string title,
        [FromForm] string documentType,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
            return BadRequest("The file is empty.");

        if (!string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only PDF files are supported for now.");

        await using Stream content = file.OpenReadStream();

        UploadResult result;
        try
        {
            result = await documents.UploadAsync(
                // No sign-in yet, so we record a placeholder. Real users come with authentication later.
                new UploadRequest(content, file.FileName, title, documentType, UploadedBy: "admin@local"),
                cancellationToken);
        }
        catch (InvalidDocumentException ex)
        {
            return BadRequest(ex.Message);
        }

        if (result.AlreadyExisted)
            return Ok(result); // 200: nothing new created

        return CreatedAtAction(nameof(Get), new { id = result.DocumentId }, result); // 201
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await documents.ListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var document = await documents.GetAsync(id, cancellationToken);
        return document is null ? NotFound() : Ok(document);
    }

    /// <summary>The extracted text of one page, to check what the AI will see.</summary>
    [HttpGet("{id:guid}/pages/{pageNumber:int}")]
    public async Task<IActionResult> GetPage(Guid id, int pageNumber, CancellationToken cancellationToken)
    {
        string? text = await documents.GetPageTextAsync(id, pageNumber, cancellationToken);
        return text is null ? NotFound() : Ok(new { pageNumber, text });
    }
}