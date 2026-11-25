using DocSummarizer.Core.Summarization;
using DocSummarizer.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// 1. Load settings: appsettings.json (endpoint, model) + user-secrets (API key).
var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddUserSecrets<Program>();
builder.Services.AddInfrastructure(builder.Configuration);
using var host = builder.Build();

// 2. Read the document. Pass a path, or it uses the sample file.
string path = args.Length > 0 ? args[0] : Path.Combine("..", "..", "samples", "dealer-bulletin.txt");
string documentText = await File.ReadAllTextAsync(path);
Console.WriteLine($"Document: {Path.GetFileName(path)} ({documentText.Length:N0} characters)");

// 3. Ask the model for a summary.
var summarizer = host.Services.GetRequiredService<ISummarizer>();
SummaryResult result;
try
{
    result = await summarizer.SummarizeAsync(documentText);
}
catch (System.ClientModel.ClientResultException ex)
{
    Console.WriteLine(ex.GetRawResponse()?.Content.ToString());
    throw;
}

// 4. Show the answer and what it cost in tokens.
Console.WriteLine();
Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine($"Model: {result.Model} | input tokens: {result.InputTokens} | output tokens: {result.OutputTokens}");