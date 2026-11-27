namespace DocSummarizer.Core.Documents;

/// <summary>
/// The text of one page. We keep pages separate so every AI answer can cite a page number.
/// </summary>
public sealed class DocumentPage
{
    public Guid DocumentId { get; set; }
    public int PageNumber { get; set; }
    public string Text { get; set; } = string.Empty;
}