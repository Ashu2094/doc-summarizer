namespace DocSummarizer.Core.QuestionAnswering;

/// <summary>Live Q&A: answers a dealer's question using only one document.</summary>
public interface IQuestionAnsweringService
{
    /// <summary>Returns null if the document doesn't exist or isn't published.</summary>
    Task<AskResult?> AskAsync(Guid documentId, string question, string askedBy, CancellationToken cancellationToken = default);
}

// <param name="Covered">False means the document doesn't answer the question.</param>
// <param name="CitedPages">Pages the answer comes from, so the dealer can check.</param>
public sealed record AskResult(string Answer, bool Covered, IReadOnlyList<int> CitedPages, long LatencyMs);
