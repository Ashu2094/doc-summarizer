namespace DocSummarizer.Core.Summarization;

/// <summary>
/// Turns a document's text into a short summary.
/// The rest of the app depends on this interface, never on a specific AI provider.
/// </summary>
public interface ISummarizer
{
	Task<SummaryResult> SummarizeAsync(string documentText, CancellationToken cancellationToken = default);
}
