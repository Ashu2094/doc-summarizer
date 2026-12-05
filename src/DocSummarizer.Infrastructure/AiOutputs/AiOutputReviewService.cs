using System.Text.Json;
using DocSummarizer.Core.AiOutputs;
using DocSummarizer.Core.Documents;
using DocSummarizer.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DocSummarizer.Infrastructure.AiOutputs;

public sealed class AiOutputReviewService(AppDbContext db) : IAiOutputReviewService
{
    // Same settings used to store the JSON in step 6 (camelCase names).
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<ReviewResult> ReviewAsync(
        Guid documentId, AiOutputKind kind, ReviewRequest request, CancellationToken cancellationToken = default)
    {
        AiOutput? draft = await LatestDraftAsync(documentId, kind, cancellationToken);
        if (draft is null)
            return new ReviewResult(ReviewOutcome.NoDraft, $"No {kind} draft to review.");

        // 1. Apply the admin's edit, but only if it still has the right shape.
        if (request.ContentJson is not null)
        {
            string? normalized = Normalize(kind, request.ContentJson, out string? error);
            if (normalized is null)
                return new ReviewResult(ReviewOutcome.InvalidContent, error);

            draft.ContentJson = normalized;
        }

        if (!request.Approve)
        {
            await db.SaveChangesAsync(cancellationToken);
            return new ReviewResult(ReviewOutcome.Updated);
        }

        // 2. Approve: the previously approved output of this kind is replaced, not deleted (audit trail).
        var previouslyApproved = await db.AiOutputs
            .Where(o => o.DocumentId == documentId && o.Kind == kind && o.Status == AiOutputStatus.Approved)
            .ToListAsync(cancellationToken);
        foreach (var old in previouslyApproved)
            old.Status = AiOutputStatus.Superseded;

        draft.Status = AiOutputStatus.Approved;
        draft.ApprovedBy = request.ReviewedBy;
        draft.ApprovedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        // 3. Once nothing is left to review, the document is Published.
        await UpdateDocumentStatusAsync(documentId, cancellationToken);
        return new ReviewResult(ReviewOutcome.Approved);
    }

    public async Task<ReviewResult> RejectAsync(
        Guid documentId, AiOutputKind kind, string reviewedBy, CancellationToken cancellationToken = default)
    {
        AiOutput? draft = await LatestDraftAsync(documentId, kind, cancellationToken);
        if (draft is null)
            return new ReviewResult(ReviewOutcome.NoDraft, $"No {kind} draft to reject.");

        draft.Status = AiOutputStatus.Rejected;
        draft.ApprovedBy = reviewedBy; // who reviewed it
        draft.ApprovedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        await UpdateDocumentStatusAsync(documentId, cancellationToken);
        return new ReviewResult(ReviewOutcome.Rejected);
    }

    public async Task<DealerAiView?> GetApprovedAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var document = await db.Documents
            .Where(d => d.Id == documentId)
            .Select(d => new { d.Id, d.Title })
            .FirstOrDefaultAsync(cancellationToken);
        if (document is null)
            return null;

        // Only Approved rows. Drafts never reach dealers.
        var approved = await db.AiOutputs
            .Where(o => o.DocumentId == documentId && o.Status == AiOutputStatus.Approved)
            .Select(o => new { o.Kind, o.ContentJson })
            .ToListAsync(cancellationToken);

        T? Read<T>(AiOutputKind kind) where T : class
        {
            string? json = approved.FirstOrDefault(o => o.Kind == kind)?.ContentJson;
            return json is null ? null : JsonSerializer.Deserialize<T>(json, Json);
        }

        return new DealerAiView(
            document.Id,
            document.Title,
            Read<SummaryContent>(AiOutputKind.Summary),
            Read<FaqContent>(AiOutputKind.Faq),
            Read<KeyDatesContent>(AiOutputKind.KeyDates));
    }

    private Task<AiOutput?> LatestDraftAsync(Guid documentId, AiOutputKind kind, CancellationToken cancellationToken) =>
        db.AiOutputs
            .Where(o => o.DocumentId == documentId && o.Kind == kind && o.Status == AiOutputStatus.Draft)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    /// <summary>
    /// Checks edited JSON by reading it into the matching record, then writes it back in our standard format.
    /// Returns null (with an error) if it doesn't fit, so a typo can't break the dealer page.
    /// </summary>
    private static string? Normalize(AiOutputKind kind, string contentJson, out string? error)
    {
        error = null;
        try
        {
            object? content = kind switch
            {
                AiOutputKind.Summary => JsonSerializer.Deserialize<SummaryContent>(contentJson, Json),
                AiOutputKind.Faq => JsonSerializer.Deserialize<FaqContent>(contentJson, Json),
                AiOutputKind.KeyDates => JsonSerializer.Deserialize<KeyDatesContent>(contentJson, Json),
                _ => null,
            };
            if (content is null)
            {
                error = "Content is empty.";
                return null;
            }
            return JsonSerializer.Serialize(content, content.GetType(), Json);
        }
        catch (JsonException ex)
        {
            error = $"Content does not match the {kind} format: {ex.Message}";
            return null;
        }
    }

    /// <summary>InReview while any draft is waiting; Published once at least one output is approved and none wait.</summary>
    private async Task UpdateDocumentStatusAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var statuses = await db.AiOutputs
            .Where(o => o.DocumentId == documentId)
            .Select(o => o.Status)
            .ToListAsync(cancellationToken);

        bool anyDraft = statuses.Contains(AiOutputStatus.Draft);
        bool anyApproved = statuses.Contains(AiOutputStatus.Approved);

        DocumentStatus newStatus = anyDraft ? DocumentStatus.InReview
            : anyApproved ? DocumentStatus.Published
            : DocumentStatus.InReview;

        //DocumentStatus newStatus;

        //if (anyDraft)
        //{
        //    newStatus = DocumentStatus.InReview;
        //}
        //else if (anyApproved)
        //{
        //    newStatus = DocumentStatus.Published;
        //}
        //else
        //{
        //    newStatus = DocumentStatus.InReview;
        //}

        await db.Documents
            .Where(d => d.Id == documentId)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.Status, newStatus), cancellationToken);
    }
}
