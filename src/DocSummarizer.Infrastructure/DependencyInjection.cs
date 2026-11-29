using DocSummarizer.Core.AiOutputs;
using DocSummarizer.Core.Documents;
using DocSummarizer.Core.QuestionAnswering;
using DocSummarizer.Core.Summarization;
using DocSummarizer.Infrastructure.AiOutputs;
using DocSummarizer.Infrastructure.Documents;
using DocSummarizer.Infrastructure.Llm;
using DocSummarizer.Infrastructure.Persistence;
using DocSummarizer.Infrastructure.QuestionAnswering;
using DocSummarizer.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using System.ClientModel;

namespace DocSummarizer.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Everything the Api needs: the LLM and the database.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddLlm(configuration);
        services.AddPersistence(configuration);
        services.AddDocuments(configuration);
        services.AddAiOutputs();
        return services;
    }

    /// <summary>The LLM only. The Playground uses just this, so it doesn't need a database.</summary>
    public static IServiceCollection AddLlm(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(LlmOptions.SectionName).Get<LlmOptions>()
            ?? throw new InvalidOperationException("The 'Llm' section is missing from configuration.");

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException(
                "Llm:ApiKey is not set. Run: dotnet user-secrets set \"Llm:ApiKey\" \"<your key>\"");
        }

        services.AddSingleton(options);

        // Gemini (and Groq) speak the same API shape as OpenAI, so we reuse the
        // OpenAI client and just point it at a different endpoint.
        services.AddChatClient(_ =>
            new OpenAIClient(
                    new ApiKeyCredential(options.ApiKey),
                    new OpenAIClientOptions { Endpoint = new Uri(options.Endpoint) })
                .GetChatClient(options.Model)
                .AsIChatClient());

        services.AddTransient<ISummarizer, LlmSummarizer>();

        return services;
    }

    /// <summary>SQL Server through EF Core.</summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:Default is not set. Run: dotnet user-secrets set \"ConnectionStrings:Default\" \"<connection string>\"");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

        return services;
    }

    /// <summary>Upload, storage and text extraction.</summary>
    public static IServiceCollection AddDocuments(this IServiceCollection services, IConfiguration configuration)
    {
        var storageOptions = configuration.GetSection(StorageOptions.SectionName).Get<StorageOptions>() ?? new StorageOptions();
        services.AddSingleton(storageOptions);
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddSingleton<ITextExtractor, PdfPigTextExtractor>();
        services.AddScoped<IDocumentService, DocumentService>();
        return services;
    }

    /// <summary>Generating the summary, FAQ and key dates (needs AddLlm and AddPersistence).</summary>
    public static IServiceCollection AddAiOutputs(this IServiceCollection services)
    {
        services.AddTransient<IAiOutputGenerator, LlmOutputGenerator>();
        services.AddScoped<IDocumentProcessor, DocumentProcessor>();
        services.AddScoped<IAiOutputReviewService, AiOutputReviewService>();
        services.AddScoped<IQuestionAnsweringService, QuestionAnsweringService>();
        return services;
    }
}
