namespace DocSummarizer.Infrastructure.Llm;

/// <summary>
/// Settings for the AI provider, read from the "Llm" section of configuration.
/// Endpoint and Model live in appsettings.json; ApiKey lives in user-secrets.
/// </summary>
public sealed class LlmOptions
{
    public const string SectionName = "Llm"; //constants are implicitly static in C#.

    public string Endpoint { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}