using DocSummarizer.Core.Documents;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DocSummarizer.Infrastructure.Documents;

/// <summary>
/// Reads the text layer of a digital PDF with PdfPig.
/// Scanned pages have no text layer and come back empty; OCR for those comes later.
/// </summary>
public sealed class PdfPigTextExtractor : ITextExtractor
{
    public IReadOnlyList<PageText> ExtractPages(Stream file)
    {
        PdfDocument pdf;
        try
        {
            pdf = PdfDocument.Open(file);
        }
        catch (Exception ex)
        {
            // Turn PdfPig's own errors into our Core exception, so the Api doesn't depend on PdfPig.
            throw new InvalidDocumentException("The file is not a readable PDF.", ex);
        }

        using var _ = pdf;
        //using var ensures pdf.Dispose() is called automatically when the method exits, including when an exception occurs during extraction.

        var pages = new List<PageText>();
        foreach (var page in pdf.GetPages())
        {
            // ContentOrderTextExtractor keeps reading order and line breaks,
            // which gives the LLM cleaner text than page.Text.
            string text = ContentOrderTextExtractor.GetText(page);//extracts text in reading order.
            pages.Add(new PageText(page.Number, text.Trim()));
        }

        return pages;
    }
}