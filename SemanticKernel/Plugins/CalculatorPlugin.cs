using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernel.Plugins;

public sealed class CalculatorPlugin
{
    [KernelFunction("calculate")]
    [Description("Realiza operações matemáticas básicas: soma, subtração, multiplicação ou divisão.")]
    public string Calculate(
        [Description("Primeiro número")] double a,
        [Description("Segundo número")] double b,
        [Description("Operação: add, subtract, multiply ou divide")] string operation)
    {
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
            return $"Operação '{operation}' não suportada. Use: add, subtract, multiply ou divide.";
        }

        if (double.IsNaN(result))
        {
            return "Erro: divisão por zero.";
        }

        return $"Resultado: {a} {operation} {b} = {result}";
    }
}
