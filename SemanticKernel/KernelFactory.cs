using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using SemanticKernel.Plugins;

namespace SemanticKernel;

public static class KernelFactory
{
    private static readonly Uri GroqEndpoint = new("https://api.groq.com/openai/v1");

    private const string SystemPrompt =
        """
        Você é um assistente que responde perguntas do usuário.
        Use as funções disponíveis sempre que a pergunta envolver clima, horário, cálculos ou produtos.
        Responda em português de forma clara e objetiva.
        Se nenhuma função for necessária, responda diretamente.
        """;

    public static Kernel Create(string apiKey, string modelId = "llama-3.3-70b-versatile")
    {
        var builder = Kernel.CreateBuilder();

#pragma warning disable SKEXP0010
        builder.AddOpenAIChatCompletion(modelId, GroqEndpoint, apiKey);
#pragma warning restore SKEXP0010

        var kernel = builder.Build();

        kernel.ImportPluginFromObject(new WeatherPlugin(), "Weather");
        kernel.ImportPluginFromObject(new TimePlugin(), "Time");
        kernel.ImportPluginFromObject(new CalculatorPlugin(), "Calculator");
        kernel.ImportPluginFromObject(new ProductPlugin(), "Products");

        return kernel;
    }

    public static ChatHistory CreateChatHistory() =>
        new(SystemPrompt);

    public static OpenAIPromptExecutionSettings CreateExecutionSettings() =>
        new()
        {
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
            Temperature = 0.2,
        };
}
