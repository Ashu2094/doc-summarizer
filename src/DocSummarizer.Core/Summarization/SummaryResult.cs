namespace DocSummarizer.Core.Summarization;

/// <summary>The summary text plus how many tokens it cost and which model wrote it.</summary>
public sealed record SummaryResult(
    string Text,
    string Model,
    long? InputTokens,
    long? OutputTokens
);