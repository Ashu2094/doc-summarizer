namespace DocSummarizer.Core.AiOutputs;

// The exact shapes we ask the model to return. The LLM gets these as a JSON schema,
// so its answer can be parsed straight into these records and stored as JSON.
// Every item carries the page it came from, so the UI can show "(page 3)".

/// <summary>Summary card: 5 to 8 bullets plus one "why this matters" line.</summary>
public sealed record SummaryContent(IReadOnlyList<SummaryBullet> Bullets, string WhyThisMatters);

public sealed record SummaryBullet(string Text, int Page);

/// <summary>Generated FAQ: 8 to 12 question and answer pairs.</summary>
public sealed record FaqContent(IReadOnlyList<FaqItem> Items);

public sealed record FaqItem(string Question, string Answer, int Page);

/// <summary>Key dates and obligations, shown as a checklist.</summary>
public sealed record KeyDatesContent(IReadOnlyList<KeyDateItem> Items);

/// <param name="Date">ISO date (yyyy-MM-dd) exactly as stated in the document.</param>
/// <param name="ResponsibleRole">Who must act, for example "Service manager", if the document says.</param>
/// <param name="Amount">Money amount with currency, if any, for example "35 EUR".</param>
public sealed record KeyDateItem(string Date, string Action, string? ResponsibleRole, string? Amount, int Page);
