using System.ComponentModel;
using Microsoft.SemanticKernel;
using SemanticKernel.Domain.Abstractions;

namespace SemanticKernel.Infrastructure.Plugins;

public sealed class CalculatorPlugin(IPluginRagService rag)
{
    [KernelFunction("calculate")]
    [Description("Realiza operações matemáticas básicas: soma, subtração, multiplicação ou divisão.")]
    public async Task<string> Calculate(
        [Description("Primeiro número")] double a,
        [Description("Segundo número")] double b,
        [Description("Operação: add, subtract, multiply ou divide")] string operation,
        CancellationToken cancellationToken = default)
    {
        var ragContext = await rag.GetPluginContextAsync(
            "Calculator",
            $"{operation} {a} {b} cálculo matemática",
            cancellationToken: cancellationToken);

        var result = operation.Trim().ToLowerInvariant() switch
        {
            "add" or "soma" or "+" => a + b,
            "subtract" or "subtracao" or "subtração" or "-" => a - b,
            "multiply" or "multiplicacao" or "multiplicação" or "*" => a * b,
            "divide" or "divisao" or "divisão" or "/" when b != 0 => a / b,
            "divide" or "divisao" or "divisão" or "/" => double.NaN,
            _ => double.NaN
        };

        if (double.IsNaN(result) && operation is not ("divide" or "divisao" or "divisão" or "/"))
        {
            return AppendRagContext(
                $"Operação '{operation}' não suportada. Use: add, subtract, multiply ou divide.",
                ragContext);
        }

        if (double.IsNaN(result))
        {
            return AppendRagContext("Erro: divisão por zero.", ragContext);
        }

        return AppendRagContext($"Resultado: {a} {operation} {b} = {result}", ragContext);
    }

    private static string AppendRagContext(string response, string? ragContext) =>
        string.IsNullOrWhiteSpace(ragContext) ? response : $"{response}\n\nContexto RAG (Calculator):\n{ragContext}";
}
