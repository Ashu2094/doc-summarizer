using System.Text.Json;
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
    [RequestSizeLimit(MaxFileBytes)]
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

    /// <summary>The AI outputs (summary, FAQ, key dates) for a document, including drafts.</summary>
    [HttpGet("{id:guid}/outputs")]
    public async Task<IActionResult> GetOutputs(Guid id, CancellationToken cancellationToken)
    {
        var outputs = await documents.GetOutputsAsync(id, cancellationToken);
        if (outputs is null)
            return NotFound();

        // Send the stored JSON as real JSON, not as a string with escaped quotes.
        return Ok(outputs.Select(o => new
        {
            o.Id,
            o.Kind,
            o.Status,
            o.Model,
            o.PromptVersion,
            o.InputTokens,
            o.OutputTokens,
            o.CreatedAt,
            Content = JsonDocument.Parse(o.ContentJson).RootElement,
        }));
    }

    /// <summary>Run the AI processing again, for example after a failure or a prompt change.</summary>
    [HttpPost("{id:guid}/process")]
    public async Task<IActionResult> Process(Guid id, CancellationToken cancellationToken) =>
        await documents.RequestProcessingAsync(id, cancellationToken)
            ? Accepted() // 202: queued, the background worker does the work
            : NotFound();
}
