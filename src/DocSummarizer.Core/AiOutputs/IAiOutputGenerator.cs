using DocSummarizer.Core.Documents;

namespace DocSummarizer.Core.AiOutputs;

/// <summary>Asks the AI for one kind of output (summary, FAQ or key dates) for a document's pages.</summary>
public interface IAiOutputGenerator
{
    Task<GeneratedOutput> GenerateAsync
    (
        AiOutputKind kind, //Summary, FAQs, Keydates
        IReadOnlyList<PageText> pages, 
        CancellationToken cancellationToken = default
    );
}

public sealed record GeneratedOutput(
    AiOutputKind Kind,
    string ContentJson,
    string Model,
    string PromptVersion,
    long? InputTokens,
    long? OutputTokens
);
