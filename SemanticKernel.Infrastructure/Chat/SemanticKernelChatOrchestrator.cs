using System.Collections.Concurrent;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using SemanticKernel.Domain.Abstractions;
using SemanticKernel.Domain.Options;
using SemanticKernel.Infrastructure.SemanticKernel;

namespace SemanticKernel.Infrastructure.Chat;

public sealed class SemanticKernelChatOrchestrator : IChatOrchestrator
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chatCompletion;
    private readonly OpenAIPromptExecutionSettings _executionSettings;
    private readonly ConcurrentDictionary<string, ChatHistory> _sessions = new();
    private readonly string _modelId;

    public SemanticKernelChatOrchestrator(IPluginRagService ragService, IOptions<GroqOptions> options)
    {
        var groqOptions = options.Value;
        var apiKey = ResolveApiKey(groqOptions);

        _modelId = groqOptions.Model;

        _kernel = KernelFactory.Create(apiKey, ragService, _modelId);
        _chatCompletion = _kernel.GetRequiredService<IChatCompletionService>();
        _executionSettings = KernelFactory.CreateExecutionSettings();
    }

    public string ProviderName => "Groq";

    public string ModelId => _modelId;

    public async Task<string> SendMessageAsync(
        string sessionId,
        string message,
        string? ragContext,
        CancellationToken cancellationToken = default)
    {
        var userMessage = BuildUserMessage(message, ragContext);
        var history = _sessions.GetOrAdd(sessionId, _ => KernelFactory.CreateChatHistory());
        history.AddUserMessage(userMessage);

        var response = await _chatCompletion.GetChatMessageContentAsync(
            history,
            _executionSettings,
            _kernel,
            cancellationToken);

        history.Add(response);

        return response.Content ?? "Não foi possível gerar uma resposta.";
    }

    public void ResetSession(string sessionId) =>
        _sessions.TryRemove(sessionId, out _);

    private static string ResolveApiKey(GroqOptions options)
    {
        var apiKey = options.ApiKey;

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");
        }

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Configure GROQ_API_KEY ou Groq:ApiKey.");
        }

        return apiKey;
    }

    private static string BuildUserMessage(string message, string? ragContext)
    {
        if (string.IsNullOrWhiteSpace(ragContext))
        {
            return message;
        }

        return $"""
            Contexto recuperado via RAG:
            {ragContext}

            Pergunta do usuário:
            {message}
            """;
    }
}
