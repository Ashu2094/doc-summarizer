namespace DocSummarizer.Core.Documents;

/// <summary>The document use cases the Api calls. No HTTP or EF Core details here.</summary>
public interface IDocumentService
{
    Task<UploadResult> UploadAsync(UploadRequest request, CancellationToken cancellationToken = default);//Upload documents
    Task<IReadOnlyList<DocumentSummaryDto>> ListAsync(CancellationToken cancellationToken = default);//List uploaded documents.
    Task<DocumentDetailsDto?> GetAsync(Guid id, CancellationToken cancellationToken = default);//Get document details
    Task<string?> GetPageTextAsync(Guid id, int pageNumber, CancellationToken cancellationToken = default);//Retrieve page text.

    /// <summary>All AI outputs for a document, newest first (drafts included, for the admin view).</summary>
    Task<IReadOnlyList<AiOutputDto>?> GetOutputsAsync(Guid id, CancellationToken cancellationToken = default);//Retrieve AI-generated outputs.

    /// <summary>Queue the document to be processed again. Removes its drafts. Returns false if not found.</summary>
    Task<bool> RequestProcessingAsync(Guid id, CancellationToken cancellationToken = default);//Request document processing again.
}

public sealed record UploadRequest(Stream Content, string FileName, string Title, string DocumentType, string UploadedBy);

/// <summary>Either a new document, or the existing one if the same file was already uploaded.</summary>
public sealed record UploadResult(Guid DocumentId, int PageCount, int EmptyPageCount, bool AlreadyExisted);

public sealed record DocumentSummaryDto(Guid Id, string Title, string DocumentType, string Status, DateTimeOffset UploadedAt);

public sealed record AiOutputDto(
    Guid Id,
    string Kind,
    string Status,
    string Model,
    string PromptVersion,
    long? InputTokens,
    long? OutputTokens,
    DateTimeOffset CreatedAt,
    string ContentJson);

public sealed record DocumentDetailsDto(
    Guid Id,
    string Title,
    string DocumentType,
    string FileName,
    string Status,
    string UploadedBy,
    DateTimeOffset UploadedAt,
    int PageCount,
    string? Error);