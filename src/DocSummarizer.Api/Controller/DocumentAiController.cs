using DocSummarizer.Core.AiOutputs;
using Microsoft.AspNetCore.Mvc;

namespace DocSummarizer.Api.Controllers;

/// <summary>What the dealer page reads: approved summary, FAQ and key dates only. No LLM call happens here.</summary>
[ApiController]
[Route("api/documents/{id:guid}/ai")]
public sealed class DocumentAiController(IAiOutputReviewService reviews) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var view = await reviews.GetApprovedAsync(id, cancellationToken);
        return view is null ? NotFound() : Ok(view);
    }
}
