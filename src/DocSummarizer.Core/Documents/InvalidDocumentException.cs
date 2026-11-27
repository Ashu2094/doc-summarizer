namespace DocSummarizer.Core.Documents;

/// <summary>The uploaded file can't be read, for example a corrupt or password-protected PDF.</summary>
public sealed class InvalidDocumentException(string message, Exception? inner = null) : Exception(message, inner);