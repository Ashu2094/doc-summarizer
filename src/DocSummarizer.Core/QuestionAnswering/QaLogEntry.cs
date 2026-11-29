namespace DocSummarizer.Core.QuestionAnswering;

/// <summary>
/// One dealer question and the answer we gave. Used for the pilot metrics,
/// for finding "not covered" questions (gaps in the documents), and for audits.
/// </summary>
public sealed class QaLogEntry
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }

    /// <summary>Who asked. A placeholder until sign-in exists; later the dealer and user ids.</summary>
    public string AskedBy { get; set; } = string.Empty;

    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;

    /// <summary>False when the answer was "not covered in this document".</summary>
    public bool Covered { get; set; }

    /// <summary>The cited page numbers as JSON, for example [2,3].</summary>
    public string CitedPagesJson { get; set; } = "[]";

    public string Model { get; set; } = string.Empty;
    public string PromptVersion { get; set; } = string.Empty;
    public long? InputTokens { get; set; }
    public long? CachedInputTokens { get; set; }
    public long? OutputTokens { get; set; }
    public long LatencyMs { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
