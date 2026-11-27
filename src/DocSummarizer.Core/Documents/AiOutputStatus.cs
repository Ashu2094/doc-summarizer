namespace DocSummarizer.Core.Documents;

public enum AiOutputStatus
{
    Draft,     // generated, not yet reviewed
    Approved,  // an admin approved it, dealers can see it
    Rejected,  // an admin rejected it
}