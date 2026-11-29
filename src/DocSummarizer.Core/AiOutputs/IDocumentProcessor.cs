namespace DocSummarizer.Core.AiOutputs;

/// <summary>Runs the precompute for documents waiting in the queue.</summary>
public interface IDocumentProcessor
{
    /// <summary>Processes the oldest waiting document. Returns false when nothing is waiting.</summary>
    Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default);
}
