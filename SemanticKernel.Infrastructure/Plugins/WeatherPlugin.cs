using System.ComponentModel;
using Microsoft.SemanticKernel;
using SemanticKernel.Domain.Abstractions;

namespace SemanticKernel.Infrastructure.Plugins;

public sealed class WeatherPlugin(IPluginRagService rag)
{
    private static readonly Dictionary<string, (int TempC, string Condition)> WeatherData = new(StringComparer.OrdinalIgnoreCase)
    {
        ["São Paulo"] = (24, "Parcialmente nublado"),
        ["Rio de Janeiro"] = (29, "Ensolarado"),
        ["Curitiba"] = (18, "Chuvoso"),
        ["Tokyo"] = (22, "Nublado"),
        ["New York"] = (15, "Ventoso"),
    };

    [KernelFunction("get_weather")]
    [Description("Obtém a temperatura e condição climática atual de uma cidade.")]
    public async Task<string> GetWeather(
        [Description("Nome da cidade, por exemplo: São Paulo, Rio de Janeiro, Tokyo")] string city,
        CancellationToken cancellationToken = default)
    {
        var ragContext = await rag.GetPluginContextAsync("Weather", $"{city} clima tempo", cancellationToken: cancellationToken);

        if (WeatherData.TryGetValue(city.Trim(), out var weather))
        {
            return AppendRagContext($"Clima em {city}: {weather.TempC}°C, {weather.Condition}.", ragContext);
        }

        var available = string.Join(", ", WeatherData.Keys);
        return AppendRagContext($"Cidade '{city}' não encontrada. Cidades disponíveis: {available}.", ragContext);
    }

    private static string AppendRagContext(string response, string? ragContext) =>
        string.IsNullOrWhiteSpace(ragContext) ? response : $"{response}\n\nContexto RAG (Weather):\n{ragContext}";
}
