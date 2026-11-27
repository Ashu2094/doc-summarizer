namespace DocSummarizer.Core.Documents;

/// <summary>
/// Saves and opens uploaded files. A local folder for now; Azure Blob Storage or
/// SharePoint later, by writing another implementation of this interface.
/// </summary>
public interface IFileStorage
{
    /// <returns>The path to store in Document.StoragePath.</returns>
    Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default);

    Stream OpenRead(string storagePath);
}