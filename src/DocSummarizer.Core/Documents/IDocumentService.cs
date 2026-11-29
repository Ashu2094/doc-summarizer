namespace DocSummarizer.Core.Documents;

/// <summary>The document use cases the Api calls. No HTTP or EF Core details here.</summary>
public interface IDocumentService
{
    Task<UploadResult> UploadAsync(UploadRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DocumentSummaryDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<DocumentDetailsDto?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<string?> GetPageTextAsync(Guid id, int pageNumber, CancellationToken cancellationToken = default);
}

public sealed record UploadRequest(Stream Content, string FileName, string Title, string DocumentType, string UploadedBy);

/// <summary>Either a new document, or the existing one if the same file was already uploaded.</summary>
public sealed record UploadResult(Guid DocumentId, int PageCount, int EmptyPageCount, bool AlreadyExisted);

public sealed record DocumentSummaryDto(Guid Id, string Title, string DocumentType, string Status, DateTimeOffset UploadedAt);

public sealed record DocumentDetailsDto(
    Guid Id,
    string Title,
    string DocumentType,
    string FileName,
    string Status,
    string UploadedBy,
    DateTimeOffset UploadedAt,
    int PageCount
);