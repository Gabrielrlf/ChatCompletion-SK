using System.ComponentModel;
using Microsoft.SemanticKernel;
using SemanticKernel.Domain.Abstractions;

namespace SemanticKernel.Infrastructure.Plugins;

public sealed class TimePlugin(IPluginRagService rag)
{
    private static readonly Dictionary<string, TimeSpan> UtcOffsets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["São Paulo"] = TimeSpan.FromHours(-3),
        ["Rio de Janeiro"] = TimeSpan.FromHours(-3),
        ["Brasília"] = TimeSpan.FromHours(-3),
        ["Tokyo"] = TimeSpan.FromHours(9),
        ["New York"] = TimeSpan.FromHours(-5),
        ["Londres"] = TimeSpan.FromHours(0),
        ["Paris"] = TimeSpan.FromHours(1),
    };

    [KernelFunction("get_current_time")]
    [Description("Retorna a hora atual em uma cidade ou fuso horário.")]
    public async Task<string> GetCurrentTime(
        [Description("Nome da cidade, por exemplo: São Paulo, Tokyo, New York")] string city,
        CancellationToken cancellationToken = default)
    {
        var ragContext = await rag.GetPluginContextAsync("Time", $"{city} horário fuso", cancellationToken: cancellationToken);

        if (!UtcOffsets.TryGetValue(city.Trim(), out var offset))
        {
            var available = string.Join(", ", UtcOffsets.Keys);
            return AppendRagContext($"Cidade '{city}' não encontrada. Cidades disponíveis: {available}.", ragContext);
        }

        var localTime = DateTime.UtcNow.Add(offset);
        return AppendRagContext(
            $"Horário em {city}: {localTime:dd/MM/yyyy HH:mm:ss} (UTC{offset:+/-hh\\:mm}).",
            ragContext);
    }

    private static string AppendRagContext(string response, string? ragContext) =>
        string.IsNullOrWhiteSpace(ragContext) ? response : $"{response}\n\nContexto RAG (Time):\n{ragContext}";
}
