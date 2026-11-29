namespace DocSummarizer.Infrastructure.AiOutputs;

/// <summary>
/// The instructions for each output. Change the wording, then bump the version,
/// so every stored output records which prompt produced it.
/// </summary>
internal static class Prompts
{
    // Shared rules that every prompt starts with.
    private const string Rules = """
        You work for a bike manufacturer's dealer portal. Your readers are busy dealership staff.
        The document is given page by page, each page starting with a marker like [Page 1].
        Rules:
        - Use only information that is in the document. Never guess or add outside knowledge.
        - For every item, set "page" to the page number where the information appears.
        - Write in plain, short English.
        """;

    public const string SummaryVersion = "summary-v1";
    public const string Summary = Rules + """

        Task: write a summary card.
        - 5 to 8 bullets with the most important facts: what changes, deadlines, money, who must act.
        - Each bullet is one sentence of at most 25 words.
        - "whyThisMatters" is one sentence telling a dealer why they should care.
        """;

    public const string FaqVersion = "faq-v1";
    public const string Faq = Rules + """

        Task: write 8 to 12 questions a dealer would likely ask about this document, with answers.
        - Questions are short and in a dealer's words, for example "When is the deadline for warranty claims?".
        - Answers are 1 to 3 sentences, taken only from the document.
        - Do not write questions the document cannot answer.
        """;

    public const string KeyDatesVersion = "keydates-v1";
    public const string KeyDates = Rules + """

        Task: list every date, deadline and obligation in the document.
        - "date" is in yyyy-MM-dd format. Only include dates that are written in the document.
          Never invent or calculate a date. If an obligation has no date, leave it out.
        - "action" says what must be done, starting with a verb.
        - "responsibleRole" is who must do it, or null if the document doesn't say.
        - "amount" is the money amount with currency, or null if there is none.
        - If there are no dates, return an empty list.
        """;
}
