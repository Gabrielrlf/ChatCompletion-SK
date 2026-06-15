using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernel.Plugins;

public sealed class WeatherPlugin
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
    public string GetWeather(
        [Description("Nome da cidade, por exemplo: São Paulo, Rio de Janeiro, Tokyo")] string city)
    {
        if (WeatherData.TryGetValue(city.Trim(), out var weather))
        {
            return $"Clima em {city}: {weather.TempC}°C, {weather.Condition}.";
        }

        var available = string.Join(", ", WeatherData.Keys);
        return $"Cidade '{city}' não encontrada. Cidades disponíveis: {available}.";
    }
}
