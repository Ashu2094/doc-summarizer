using System.ClientModel;
using DocSummarizer.Core.Summarization;
using DocSummarizer.Infrastructure.Llm;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;

namespace DocSummarizer.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the AI services. Both the Playground and the Api call this,
    /// so they are wired up the same way.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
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
        // Step 1: Create credentials
        //var credential = new ApiKeyCredential(options.ApiKey);

        //// Step 2: Configure the API endpoint
        //var clientOptions = new OpenAIClientOptions
        //{
        //    Endpoint = new Uri(options.Endpoint)
        //};

        //// Step 3: Create the OpenAI SDK client
        //var openAIClient = new OpenAIClient(
        //    credential,
        //    clientOptions
        //);

        //// Step 4: Select the AI model
        //var chatClient = openAIClient.GetChatClient(options.Model);

        //// Step 5: Adapt it to Microsoft's common interface
        //IChatClient aiClient = chatClient.AsIChatClient();

        services.AddChatClient(_ =>
    new OpenAIClient(
            new ApiKeyCredential(options.ApiKey),
            new OpenAIClientOptions { Endpoint = new Uri(options.Endpoint) })
        .GetChatClient(options.Model)
        .AsIChatClient());


        services.AddTransient<ISummarizer, LlmSummarizer>();

        return services;
    }
}