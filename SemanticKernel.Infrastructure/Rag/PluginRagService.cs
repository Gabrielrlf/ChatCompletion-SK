using System.Text.RegularExpressions;
using SemanticKernel.Domain.Abstractions;
using SemanticKernel.Domain.Models;
using SemanticKernel.Infrastructure.Rag.Knowledge;

namespace SemanticKernel.Infrastructure.Rag;

public sealed partial class PluginRagService : IPluginRagService
{
    private readonly List<IndexedChunk> _chunks = [];
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private Task? _initializationTask;

    public Task EnsureInitializedAsync(CancellationToken cancellationToken = default)
    {
        _initializationTask ??= InitializeAsync(cancellationToken);
        return _initializationTask;
    }

    public async Task<IReadOnlyList<RagSearchResult>> SearchAsync(
        string plugin,
        string query,
        int topK = 2,
        CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);

        return RankChunks(
            query,
            chunk => chunk.Plugin.Equals(plugin, StringComparison.OrdinalIgnoreCase),
            topK);
    }

    public async Task<string?> GetPluginContextAsync(
        string plugin,
        string query,
        int topK = 2,
        CancellationToken cancellationToken = default)
    {
        var results = await SearchAsync(plugin, query, topK, cancellationToken);
        return FormatResults(results);
    }

    public async Task<string?> GetCombinedContextAsync(
        string query,
        int topKPerPlugin = 1,
        CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);

        var results = new List<RagSearchResult>();

        foreach (var plugin in PluginKnowledge.Documents.Keys)
        {
            results.AddRange(RankChunks(
                query,
                chunk => chunk.Plugin.Equals(plugin, StringComparison.OrdinalIgnoreCase),
                topKPerPlugin));
        }

        return FormatResults(results.OrderByDescending(result => result.Score).ToList());
    }

    private async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await _initLock.WaitAsync(cancellationToken);

        try
        {
            if (_chunks.Count > 0)
            {
                return;
            }

            foreach (var (plugin, documents) in PluginKnowledge.Documents)
            {
                foreach (var document in documents)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    _chunks.Add(new IndexedChunk(plugin, document, Tokenize(document)));
                }
            }
        }
        finally
        {
            _initLock.Release();
        }
    }

    private IReadOnlyList<RagSearchResult> RankChunks(
        string query,
        Func<IndexedChunk, bool> predicate,
        int topK)
    {
        var queryTerms = Tokenize(query);

        return _chunks
            .Where(predicate)
            .Select(chunk => new RagSearchResult(
                chunk.Plugin,
                chunk.Content,
                Score(queryTerms, chunk.Terms, query, chunk.Content)))
            .OrderByDescending(result => result.Score)
            .Where(result => result.Score > 0)
            .Take(topK)
            .ToList();
    }

    private static double Score(
        HashSet<string> queryTerms,
        HashSet<string> documentTerms,
        string rawQuery,
        string document)
    {
        if (queryTerms.Count == 0)
        {
            return 0;
        }

        var overlap = queryTerms.Count(term => documentTerms.Contains(term));
        var overlapScore = overlap / (double)queryTerms.Count;

        var phraseBonus = document.Contains(rawQuery, StringComparison.OrdinalIgnoreCase) ? 0.35 : 0;
        var partialBonus = queryTerms.Count(term =>
            documentTerms.Any(documentTerm => documentTerm.Contains(term, StringComparison.OrdinalIgnoreCase)))
            / (double)queryTerms.Count * 0.15;

        return overlapScore + phraseBonus + partialBonus;
    }

    private static HashSet<string> Tokenize(string text)
    {
        return TokenRegex().Split(text.ToLowerInvariant())
            .Where(token => token.Length > 2)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static string? FormatResults(IReadOnlyList<RagSearchResult> results)
    {
        if (results.Count == 0)
        {
            return null;
        }

        return string.Join(
            Environment.NewLine,
            results.Select(result => $"- [{result.Plugin}] {result.Content}"));
    }

    [GeneratedRegex(@"[^\p{L}\p{N}]+", RegexOptions.Compiled)]
    private static partial Regex TokenRegex();

    private sealed record IndexedChunk(string Plugin, string Content, HashSet<string> Terms);
}
