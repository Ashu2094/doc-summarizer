namespace DocSummarizer.Core.Documents;

/// <summary>
/// Something the AI generated once for a document: the summary, the FAQ or the key dates.
/// Every dealer reads the same approved copy, so only live Q&A calls the model at view time.
/// </summary>
public sealed class AiOutput
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }

    public AiOutputKind Kind { get; set; }

    /// <summary>The generated content as JSON, so the UI can show bullets, Q&A pairs or a date list.</summary>
    public string ContentJson { get; set; } = string.Empty;

    // Which model and prompt produced it, so we can compare quality and cost later.
    public string Model { get; set; } = string.Empty;
    public string PromptVersion { get; set; } = string.Empty;
    public long? InputTokens { get; set; }
    public long? OutputTokens { get; set; }

    public AiOutputStatus Status { get; set; } = AiOutputStatus.Draft;
    public DateTimeOffset CreatedAt { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
}