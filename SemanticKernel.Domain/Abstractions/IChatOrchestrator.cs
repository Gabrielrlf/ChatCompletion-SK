namespace SemanticKernel.Domain.Abstractions;

public interface IChatOrchestrator
{
    string ProviderName { get; }

    string ModelId { get; }

    Task<string> SendMessageAsync(
        string sessionId,
        string message,
        string? ragContext,
        CancellationToken cancellationToken = default);

    void ResetSession(string sessionId);
}
