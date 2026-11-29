using System.ComponentModel.DataAnnotations;
using DocSummarizer.Core.QuestionAnswering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DocSummarizer.Api.Controllers;

/// <summary>Live Q&A for dealers. The only dealer feature that calls the model, so it's rate limited.</summary>
[ApiController]
[Route("api/documents/{id:guid}/ask")]
public sealed class DocumentQaController(IQuestionAnsweringService qa) : ControllerBase
{
    private const string CurrentUser = "dealer@local"; // placeholder until sign-in

    [HttpPost]
    [EnableRateLimiting("ask")]
    public async Task<IActionResult> Ask(Guid id, AskBody body, CancellationToken cancellationToken)
    {
        var result = await qa.AskAsync(id, body.Question.Trim(), CurrentUser, cancellationToken);
        return result is null
            ? NotFound("Document not found or not published.")
            : Ok(result);
    }

    // [ApiController] checks these automatically and returns 400 if they fail.
    public sealed record AskBody([Required, StringLength(500, MinimumLength = 3)] string Question);
}
