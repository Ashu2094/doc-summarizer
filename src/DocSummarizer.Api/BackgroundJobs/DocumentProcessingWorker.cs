using DocSummarizer.Core.AiOutputs;
using static System.Net.Mime.MediaTypeNames;

namespace DocSummarizer.Api.BackgroundJobs;

/// <summary>
/// Runs inside the Api in the background. Every 10 seconds it checks for uploaded documents
/// and processes them, so the upload request returns immediately and never waits for the LLM.
/// </summary>
public sealed class DocumentProcessingWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<DocumentProcessingWorker> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(10);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(PollInterval);
        do
        {
            try
            {
                // A background service lives for the whole app, but AppDbContext is per request,
                // so we create a fresh scope for each round.
                using var scope = scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<IDocumentProcessor>();

                // Keep going while there is work, then wait for the next tick.
                while (await processor.ProcessNextAsync(stoppingToken)) { }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                // Never let one error stop the worker, for example the database restarting.
                logger.LogError(ex, "Document processing round failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}

//BackgroundService is a built-in ASP.NET Core class used to create long-running background tasks.

//By inheriting from it, our class becomes a background service managed by the.NET hosting system.

//It starts when the application starts and stops when the application shuts down.
