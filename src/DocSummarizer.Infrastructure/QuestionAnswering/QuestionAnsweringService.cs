using System.Diagnostics;
using System.Text;
using System.Text.Json;
using DocSummarizer.Core.AiOutputs;
using DocSummarizer.Core.Documents;
using DocSummarizer.Core.QuestionAnswering;
using DocSummarizer.Infrastructure.AiOutputs;
using DocSummarizer.Infrastructure.Llm;
using DocSummarizer.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace DocSummarizer.Infrastructure.QuestionAnswering;

/// <summary>
/// Grounded Q&A: sends the whole document plus the dealer's question, and asks for an answer
/// with page citations, or "not covered". No vector search: our documents are small enough
/// to send whole, which is simpler and more accurate. (Retrieval is only needed for huge documents.)
/// </summary>
public sealed class QuestionAnsweringService(
    AppDbContext db,
    IChatClient chatClient,
    LlmOptions options) : IQuestionAnsweringService
{
    private const string NotCoveredAnswer = "This is not covered in this document.";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // The shape we ask the model to reply in.
    private sealed record ModelAnswer(bool Covered, string Answer, IReadOnlyList<int> Pages);

    public async Task<AskResult?> AskAsync(
        Guid documentId, string question, string askedBy, CancellationToken cancellationToken = default)
    {
        // 1. Dealers can only ask about documents an admin has approved something for.
        //    (Checking approved outputs, not the status, keeps Q&A working while a re-run is in review.)
        bool visibleToDealers = await db.AiOutputs
            .AnyAsync(o => o.DocumentId == documentId && o.Status == AiOutputStatus.Approved, cancellationToken);
        if (!visibleToDealers)
            return null;

        var pages = await db.DocumentPages
            .Where(p => p.DocumentId == documentId && p.Text != "")
            .OrderBy(p => p.PageNumber)
            .Select(p => new PageText(p.PageNumber, p.Text))
            .ToListAsync(cancellationToken);

        string? faqJson = await db.AiOutputs
            .Where(o => o.DocumentId == documentId && o.Kind == AiOutputKind.Faq && o.Status == AiOutputStatus.Approved)
            .Select(o => o.ContentJson)
            .FirstOrDefaultAsync(cancellationToken);

        // 2. Build the messages. The order matters for cost: the parts that are the same for every
        //    question (rules, document, FAQ) come first, the question last. Providers like Gemini
        //    cache a repeated beginning of a prompt and charge less for those tokens.
        List<ChatMessage> messages =
        [
            new(ChatRole.System, Prompts.Qa),
            new(ChatRole.User, BuildContext(pages, faqJson)),
            new(ChatRole.User, $"Dealer's question: {question}"),
        ];

        // 3. Ask the model, and time it (latency is a pilot metric).
        var stopwatch = Stopwatch.StartNew();
        ChatResponse<ModelAnswer> response = await chatClient.GetResponseAsync<ModelAnswer>(
            messages, new ChatOptions { Temperature = 0f }, cancellationToken: cancellationToken);
        stopwatch.Stop();
        ModelAnswer modelAnswer = response.Result;

        // 4. Don't blindly trust the model: keep only pages that exist, and if it says
        //    "covered" but cites nothing, treat it as not covered. No citation, no answer.
        var validPages = pages.Select(p => p.PageNumber).ToHashSet();
        var citedPages = (modelAnswer.Pages ?? [])
            .Where(validPages.Contains)
            .Distinct()
            .Order()
            .ToList();

        bool covered = modelAnswer.Covered && citedPages.Count > 0;
        string answer = covered ? modelAnswer.Answer.Trim() : NotCoveredAnswer;
        if (!covered)
            citedPages.Clear();

        // 5. Log every question: answered or not, with cost and speed.
        db.QaLog.Add(new QaLogEntry
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            AskedBy = askedBy,
            Question = question,
            Answer = answer,
            Covered = covered,
            CitedPagesJson = JsonSerializer.Serialize(citedPages, Json),
            Model = options.Model,
            PromptVersion = Prompts.QaVersion,
            InputTokens = response.Usage?.InputTokenCount,
            CachedInputTokens = response.Usage?.CachedInputTokenCount,
            OutputTokens = response.Usage?.OutputTokenCount,
            LatencyMs = stopwatch.ElapsedMilliseconds,
            CreatedAt = DateTimeOffset.UtcNow,
        });
        await db.SaveChangesAsync(cancellationToken);

        return new AskResult(answer, covered, citedPages, stopwatch.ElapsedMilliseconds);
    }

    private static string BuildContext(IReadOnlyList<PageText> pages, string? faqJson)
    {
        var context = new StringBuilder();
        context.AppendLine("DOCUMENT:");
        context.Append(DocumentText.Format(pages));

        if (faqJson is not null)
        {
            // The approved FAQ was reviewed by an admin, so it's a good first source.
            context.AppendLine("APPROVED FAQ (JSON):");
            context.AppendLine(faqJson);
        }

        return context.ToString();
    }
}
