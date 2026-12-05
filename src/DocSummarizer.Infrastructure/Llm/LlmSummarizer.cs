using DocSummarizer.Core.Summarization;
using Microsoft.Extensions.AI;

namespace DocSummarizer.Infrastructure.Llm;

/// <summary>
/// Summarizes a document by sending it to an LLM through IChatClient.
/// IChatClient works the same for Gemini, Groq, Ollama or Claude.
/// </summary>
public sealed class LlmSummarizer(IChatClient chatClient, LlmOptions options) : ISummarizer
{
    // The "system" message holds our instructions. The "user" message holds the document.
    private const string SystemPrompt = """
        You summarize business documents for car dealership staff.
        Write 5 to 8 short bullet points with the most important facts.
        Then add one line that starts with "Why this matters:".
        Use only information that is in the document.
        """;

    public async Task<SummaryResult> SummarizeAsync(string documentText, CancellationToken cancellationToken = default)
    {
        List<ChatMessage> messages =
        [
            new(ChatRole.System, SystemPrompt),
            new(ChatRole.User, documentText),
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return new SummaryResult(
            Text: response.Text,
            Model: options.Model,
            InputTokens: response.Usage?.InputTokenCount,
            OutputTokens: response.Usage?.OutputTokenCount
        );
    }
}