using DocSummarizer.Core.Documents;
using System.Xml;

namespace DocSummarizer.Infrastructure.Storage;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>Folder for uploaded files. Relative paths are relative to the Api folder.</summary>
    public string RootPath { get; set; } = "App_Data/uploads";
}

/// <summary>Stores files in a local folder under a new unique name.</summary>
public sealed class LocalFileStorage(StorageOptions options) : IFileStorage
{
    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        string root = Path.GetFullPath(options.RootPath);
        Directory.CreateDirectory(root);

        // Never use the uploaded name as the file name on disk: it could contain "..\" or clash.
        string storedName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName).ToLowerInvariant()}";
        //:N => This formatting removes the hyphens:
        string fullPath = Path.Combine(root, storedName);

        await using var target = File.Create(fullPath);
        await content.CopyToAsync(target, cancellationToken);

        return storedName;
    }

    public Stream OpenRead(string storagePath) =>
        File.OpenRead(Path.Combine(Path.GetFullPath(options.RootPath), storagePath));
}