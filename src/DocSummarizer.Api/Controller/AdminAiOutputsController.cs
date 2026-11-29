using System.Text.Json;
using DocSummarizer.Core.AiOutputs;
using DocSummarizer.Core.Documents;
using Microsoft.AspNetCore.Mvc;

namespace DocSummarizer.Api.Controllers;

/// <summary>
/// Admin review of AI drafts. Later this controller gets [Authorize(Roles = "Admin")]
/// once sign-in exists; for now anyone running the Api locally is the admin.
/// </summary>
[ApiController]
[Route("api/admin/documents/{id:guid}/ai/{kind}")]
public sealed class AdminAiOutputsController(IAiOutputReviewService reviews) : ControllerBase
{
    private const string CurrentUser = "admin@local"; // placeholder until sign-in

    /// <summary>Edit and/or approve the latest draft. Body: { "approve": true, "content": { ... } }</summary>
    [HttpPut]
    public async Task<IActionResult> Review(Guid id, AiOutputKind kind, ReviewBody body, CancellationToken cancellationToken)
    {
        string? contentJson = body.Content is { } content ? content.GetRawText() : null;
        var result = await reviews.ReviewAsync(id, kind, new ReviewRequest(contentJson, body.Approve, CurrentUser), cancellationToken);
        return ToHttp(result);
    }

    [HttpPost("reject")]
    public async Task<IActionResult> Reject(Guid id, AiOutputKind kind, CancellationToken cancellationToken) =>
        ToHttp(await reviews.RejectAsync(id, kind, CurrentUser, cancellationToken));

    private IActionResult ToHttp(ReviewResult result) => result.Outcome switch
    {
        ReviewOutcome.NoDraft => NotFound(result.Message),
        ReviewOutcome.InvalidContent => BadRequest(result.Message),
        _ => Ok(new { outcome = result.Outcome.ToString() }),
    };

    /// <param name="Content">Optional edited content, same shape as the draft's content.</param>
    public sealed record ReviewBody(bool Approve, JsonElement? Content);
}
