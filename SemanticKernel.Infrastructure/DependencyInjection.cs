using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SemanticKernel.Domain.Abstractions;
using SemanticKernel.Domain.Options;
using SemanticKernel.Infrastructure.Chat;
using SemanticKernel.Infrastructure.Rag;

namespace SemanticKernel.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSemanticKernelInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<GroqOptions>(options =>
        {
            configuration.GetSection(GroqOptions.SectionName).Bind(options);

            if (string.IsNullOrWhiteSpace(options.ApiKey))
            {
                options.ApiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY") ?? string.Empty;
            }

            if (string.IsNullOrWhiteSpace(options.Model))
            {
                options.Model = Environment.GetEnvironmentVariable("GROQ_MODEL") ?? "llama-3.3-70b-versatile";
            }
        });

        services.AddSingleton<IPluginRagService, PluginRagService>();
        services.AddSingleton<IChatOrchestrator, SemanticKernelChatOrchestrator>();
        services.AddHostedService<RagInitializationHostedService>();

        return services;
    }
}

internal sealed class RagInitializationHostedService(
    IPluginRagService ragService,
    ILogger<RagInitializationHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Inicializando bases RAG dos plugins...");
        await ragService.EnsureInitializedAsync(cancellationToken);
        logger.LogInformation("Bases RAG prontas.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
