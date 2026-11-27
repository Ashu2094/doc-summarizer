namespace DocSummarizer.Core.Documents;

/// <summary>
/// A document in the portal, such as a dealer bulletin or policy,
/// plus the uploaded file and its processing status.
/// </summary>
public sealed class Document
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;

    /// <summary>For example "Bulletin", "Policy" or "Warranty guide".</summary>
    public string DocumentType { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    /// <summary>Where the original file is stored (a local folder now, blob storage later).</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>SHA-256 of the file, so the same file isn't uploaded and processed twice.</summary>
    public string ContentHash { get; set; } = string.Empty;

    public DocumentStatus Status { get; set; } = DocumentStatus.Uploaded;

    /// <summary>Why processing failed, if it did.</summary>
    public string? Error { get; set; }

    public string UploadedBy { get; set; } = string.Empty;
    public DateTimeOffset UploadedAt { get; set; }

    public List<DocumentPage> Pages { get; set; } = [];
    public List<AiOutput> AiOutputs { get; set; } = [];
}