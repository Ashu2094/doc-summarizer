using DocSummarizer.Core.AiOutputs;
using DocSummarizer.Core.Documents;
using DocSummarizer.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DocSummarizer.Infrastructure.AiOutputs;

/// <summary>
/// The precompute: takes the oldest document with status Uploaded, generates the summary,
/// FAQ and key dates, and saves them as drafts for an admin to review.
/// The Documents table is the queue: Status = Uploaded means "waiting".
/// </summary>
public sealed class DocumentProcessor(
    AppDbContext db,
    IAiOutputGenerator generator,
    ILogger<DocumentProcessor> logger) : IDocumentProcessor
{
    private static readonly AiOutputKind[] KindsToGenerate =
        [AiOutputKind.Summary, AiOutputKind.Faq, AiOutputKind.KeyDates];

    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        // 1. Take the oldest waiting document, and mark it so it isn't picked twice.
        var document = await db.Documents
            .Where(d => d.Status == DocumentStatus.Uploaded)
            .OrderBy(d => d.UploadedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (document is null)
            return false;

        document.Status = DocumentStatus.Processing;
        document.Error = null;
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Processing document {DocumentId} '{Title}'", document.Id, document.Title);

        try
        {
            // 2. Load the page text, skipping empty (scanned) pages.
            var pages = await db.DocumentPages
                .Where(p => p.DocumentId == document.Id && p.Text != "")
                .OrderBy(p => p.PageNumber)
                .Select(p => new PageText(p.PageNumber, p.Text))
                .ToListAsync(cancellationToken);

            if (pages.Count == 0)
                throw new InvalidDocumentException("No text found in the document. It may be scanned, which needs OCR.");

            // 3. Generate each output. If any call fails, nothing is saved and the document is marked Failed.
            var outputs = new List<AiOutput>();
            foreach (var kind in KindsToGenerate)
            {
                GeneratedOutput generated = await generator.GenerateAsync(kind, pages, cancellationToken);
                logger.LogInformation(
                    "{Kind}: {InputTokens} input tokens, {OutputTokens} output tokens",
                    kind, generated.InputTokens, generated.OutputTokens);

                outputs.Add(new AiOutput
                {
                    Id = Guid.NewGuid(),
                    DocumentId = document.Id,
                    Kind = kind,
                    ContentJson = generated.ContentJson,
                    Model = generated.Model,
                    PromptVersion = generated.PromptVersion,
                    InputTokens = generated.InputTokens,
                    OutputTokens = generated.OutputTokens,
                    Status = AiOutputStatus.Draft,
                    CreatedAt = DateTimeOffset.UtcNow,
                });
            }

            // 4. Save all three drafts and move the document to review.
            db.AiOutputs.AddRange(outputs);
            document.Status = DocumentStatus.InReview;
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Document {DocumentId} is ready for review", document.Id);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Processing failed for document {DocumentId}", document.Id);
            db.ChangeTracker.Clear(); // forget any half-finished changes
            await db.Documents
                .Where(d => d.Id == document.Id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(d => d.Status, DocumentStatus.Failed)
                    .SetProperty(d => d.Error, ex.Message), cancellationToken);
        }

        return true;
    }
}
