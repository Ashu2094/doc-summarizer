using System.Text;
using DocSummarizer.Core.Documents;

namespace DocSummarizer.Infrastructure.Llm;

internal static class DocumentText
{
    /// <summary>Puts a [Page N] marker before each page, so the model can cite pages.</summary>
    public static string Format(IReadOnlyList<PageText> pages)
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
