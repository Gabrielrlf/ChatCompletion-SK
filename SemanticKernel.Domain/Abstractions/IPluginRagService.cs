using SemanticKernel.Domain.Models;

namespace SemanticKernel.Domain.Abstractions;

public interface IPluginRagService
{
    Task EnsureInitializedAsync(CancellationToken cancellationToken = default);

    Task<string?> GetCombinedContextAsync(
        string query,
        int topKPerPlugin = 1,
        CancellationToken cancellationToken = default);

    Task<string?> GetPluginContextAsync(
        string plugin,
        string query,
        int topK = 2,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RagSearchResult>> SearchAsync(
        string plugin,
        string query,
        int topK = 2,
        CancellationToken cancellationToken = default);
}
