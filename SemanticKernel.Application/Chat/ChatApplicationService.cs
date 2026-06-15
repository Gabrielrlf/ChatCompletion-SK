using SemanticKernel.Domain.Abstractions;

namespace SemanticKernel.Application.Chat;

public sealed class ChatApplicationService(IChatOrchestrator orchestrator, IPluginRagService ragService)
{
    public string ProviderName => orchestrator.ProviderName;

    public string ModelId => orchestrator.ModelId;

    public async Task<string> SendMessageAsync(
        string sessionId,
        string message,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            throw new ArgumentException("SessionId é obrigatório.", nameof(sessionId));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Mensagem é obrigatória.", nameof(message));
        }

        await ragService.EnsureInitializedAsync(cancellationToken);

        var ragContext = await ragService.GetCombinedContextAsync(
            message.Trim(),
            topKPerPlugin: 1,
            cancellationToken);

        return await orchestrator.SendMessageAsync(
            sessionId,
            message.Trim(),
            ragContext,
            cancellationToken);
    }

    public void ResetSession(string sessionId) =>
        orchestrator.ResetSession(sessionId);
}
