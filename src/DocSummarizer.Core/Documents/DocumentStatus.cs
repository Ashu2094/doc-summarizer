namespace DocSummarizer.Core.Documents;

public enum DocumentStatus
{
    Uploaded,    // file saved, waiting for the background job
    Processing,  // text extraction and AI generation running
    InReview,    // AI drafts ready for an admin to check
    Published,   // approved outputs visible to dealers
    Failed,      // something went wrong, see Error
}