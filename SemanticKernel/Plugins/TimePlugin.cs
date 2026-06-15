using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernel.Plugins;

public sealed class TimePlugin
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
    public string GetCurrentTime(
        [Description("Nome da cidade, por exemplo: São Paulo, Tokyo, New York")] string city)
    {
        if (!UtcOffsets.TryGetValue(city.Trim(), out var offset))
        {
            var available = string.Join(", ", UtcOffsets.Keys);
            return $"Cidade '{city}' não encontrada. Cidades disponíveis: {available}.";
        }

        var localTime = DateTime.UtcNow.Add(offset);
        return $"Horário em {city}: {localTime:dd/MM/yyyy HH:mm:ss}).";
    }
}
