using System.Text;
using System.Text.Json;
using DocSummarizer.Core.AiOutputs;
using DocSummarizer.Core.Documents;
using DocSummarizer.Infrastructure.Llm;
using Microsoft.Extensions.AI;

namespace DocSummarizer.Infrastructure.AiOutputs;

/// <summary>
/// Generates structured outputs with the LLM. GetResponseAsync&lt;T&gt; sends the C# record
/// as a JSON schema, and parses the model's JSON reply back into that record.
/// </summary>
public sealed class LlmOutputGenerator(IChatClient chatClient, LlmOptions options) : IAiOutputGenerator
{
    private static readonly JsonSerializerOptions StoredJson = new(JsonSerializerDefaults.Web);
//    These settings control how C# objects are converted into JSON.
//For example, a C# property called PageNumber will normally be serialized as pageNumber with these web defaults.

    public Task<GeneratedOutput> GenerateAsync(
        AiOutputKind kind, IReadOnlyList<PageText> pages, CancellationToken cancellationToken = default) =>
        kind switch
        {
            AiOutputKind.Summary => RunAsync<SummaryContent>(kind, Prompts.Summary, Prompts.SummaryVersion, pages, cancellationToken),
            AiOutputKind.Faq => RunAsync<FaqContent>(kind, Prompts.Faq, Prompts.FaqVersion, pages, cancellationToken),
            AiOutputKind.KeyDates => RunAsync<KeyDatesContent>(kind, Prompts.KeyDates, Prompts.KeyDatesVersion, pages, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown output kind."),
        };

    private async Task<GeneratedOutput> RunAsync<T>(
        AiOutputKind kind, string systemPrompt, string promptVersion,
        IReadOnlyList<PageText> pages, CancellationToken cancellationToken)
    {
        List<ChatMessage> messages =
        [
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, FormatDocument(pages)),
        ];

        // Low temperature = less creative, more consistent. Right for facts, wrong for poems.
        var chatOptions = new ChatOptions { Temperature = 0.2f };

        ChatResponse<T> response = await chatClient.GetResponseAsync<T>(messages, chatOptions, cancellationToken: cancellationToken);

        // .Result parses the JSON. It throws if the model returned something that doesn't fit T.
        T content = response.Result;

        return new GeneratedOutput(
            kind,
            JsonSerializer.Serialize(content, StoredJson),
            options.Model,
            promptVersion,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount);
    }

    /// <summary>Puts a [Page N] marker before each page, so the model can cite pages.</summary>
    private static string FormatDocument(IReadOnlyList<PageText> pages)
    {
        var text = new StringBuilder();
        foreach (var page in pages)
        {
            text.Append("[Page ").Append(page.PageNumber).AppendLine("]");
            text.AppendLine(page.Text);
            text.AppendLine();
        }
        return text.ToString();
    }
}
