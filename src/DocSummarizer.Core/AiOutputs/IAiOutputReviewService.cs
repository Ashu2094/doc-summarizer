using DocSummarizer.Core.Documents;

namespace DocSummarizer.Core.AiOutputs;

/// <summary>
/// The human review step: an admin edits, approves or rejects each AI draft.
/// Dealers only ever see approved outputs.
/// </summary>
public interface IAiOutputReviewService
{
    /// <summary>Edit the latest draft and/or approve it. See ReviewResult for what happened.</summary>
    Task<ReviewResult> ReviewAsync(Guid documentId, AiOutputKind kind, ReviewRequest request, CancellationToken cancellationToken = default);

    /// <summary>Reject the latest draft of this kind.</summary>
    Task<ReviewResult> RejectAsync(Guid documentId, AiOutputKind kind, string reviewedBy, CancellationToken cancellationToken = default);

    /// <summary>The approved summary, FAQ and key dates for dealers. Null if the document doesn't exist.</summary>
    Task<DealerAiView?> GetApprovedAsync(Guid documentId, CancellationToken cancellationToken = default);
}

//<param name="ContentJson">New content, if the admin edited it. Must have the same shape as the draft.</param>
//<param name="Approve">True to publish this draft to dealers.</param>
public sealed record ReviewRequest(string? ContentJson, bool Approve, string ReviewedBy);

public enum ReviewOutcome { Updated, Approved, Rejected, NoDraft, InvalidContent }

public sealed record ReviewResult(ReviewOutcome Outcome, string? Message = null);

/// <summary>What the dealer page gets. Each part is null until it has been approved.</summary>
public sealed record DealerAiView(
    Guid DocumentId,
    string Title,
    SummaryContent? Summary,
    FaqContent? Faq,
    KeyDatesContent? KeyDates);
