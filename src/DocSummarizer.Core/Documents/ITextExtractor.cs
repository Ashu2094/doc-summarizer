namespace DocSummarizer.Core.Documents;

/// <summary>Pulls the text out of a file, one entry per page.</summary>
public interface ITextExtractor
{
    IReadOnlyList<PageText> ExtractPages(Stream file);
}

public sealed record PageText
(
    int PageNumber, 
    string Text
);