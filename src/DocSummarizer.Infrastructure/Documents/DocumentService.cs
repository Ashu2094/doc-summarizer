using System.Security.Cryptography;
using DocSummarizer.Core.Documents;
using DocSummarizer.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DocSummarizer.Infrastructure.Documents;

public sealed class DocumentService(
    AppDbContext db,
    IFileStorage storage,
    ITextExtractor textExtractor) : IDocumentService
{
    public async Task<UploadResult> UploadAsync(UploadRequest request, CancellationToken cancellationToken = default)
    {
        // 1. Copy the upload into memory once, so we can hash it, store it and read it.
        //    Fine for portal documents (a few MB). Very large files would stream instead.
        using var buffer = new MemoryStream();
        await request.Content.CopyToAsync(buffer, cancellationToken);

        // 2. Same file uploaded before? Return that document instead of a duplicate.
        string hash = Convert.ToHexString(SHA256.HashData(buffer.ToArray()));
        var existing = await db.Documents
            .Where(d => d.ContentHash == hash)
            .Select(d => new { d.Id, PageCount = d.Pages.Count, EmptyPageCount = d.Pages.Count(p => p.Text == "") })
            .FirstOrDefaultAsync(cancellationToken);
        if (existing is not null)
        {
            return new UploadResult(existing.Id, existing.PageCount, existing.EmptyPageCount, AlreadyExisted: true);
        }

        // 3. Extract the text page by page. This throws if the file isn't a valid PDF.
        buffer.Position = 0;
        IReadOnlyList<PageText> pages = textExtractor.ExtractPages(buffer);

        // 4. Keep the original file, for audit and for re-processing later.
        buffer.Position = 0;
        string storagePath = await storage.SaveAsync(buffer, request.FileName, cancellationToken);

        // 5. Save the document and its pages in one transaction.
        var document = new Document
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            DocumentType = request.DocumentType,
            FileName = Path.GetFileName(request.FileName),
            StoragePath = storagePath,
            ContentHash = hash,
            Status = DocumentStatus.Uploaded,
            UploadedBy = request.UploadedBy,
            UploadedAt = DateTimeOffset.UtcNow,
            Pages = pages
                .Select(p => new DocumentPage { PageNumber = p.PageNumber, Text = p.Text })
                .ToList(),
        };

        db.Documents.Add(document);
        await db.SaveChangesAsync(cancellationToken);

        int emptyPages = pages.Count(p => p.Text.Length == 0);
        return new UploadResult(document.Id, pages.Count, emptyPages, AlreadyExisted: false);
    }

    public async Task<IReadOnlyList<DocumentSummaryDto>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.Documents
            .OrderByDescending(d => d.UploadedAt)
            .Select(d => new DocumentSummaryDto(d.Id, d.Title, d.DocumentType, d.Status.ToString(), d.UploadedAt))
            .ToListAsync(cancellationToken);

    public async Task<DocumentDetailsDto?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await db.Documents
            .Where(d => d.Id == id)
            .Select(d => new DocumentDetailsDto(
                d.Id, d.Title, d.DocumentType, d.FileName, d.Status.ToString(),
                d.UploadedBy, d.UploadedAt, d.Pages.Count))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<string?> GetPageTextAsync(Guid id, int pageNumber, CancellationToken cancellationToken = default) =>
        await db.DocumentPages
            .Where(p => p.DocumentId == id && p.PageNumber == pageNumber)
            .Select(p => p.Text)
            .FirstOrDefaultAsync(cancellationToken);
}