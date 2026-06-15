using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using SemanticKernel.Domain.Abstractions;
using SemanticKernel.Infrastructure.Plugins;

namespace SemanticKernel.Infrastructure.SemanticKernel;

internal static class KernelFactory
{
    private static readonly Uri GroqEndpoint = new("https://api.groq.com/openai/v1");

    private const string SystemPrompt =
        """
        Você é um assistente que responde perguntas do usuário.
        Use as funções disponíveis sempre que a pergunta envolver clima, horário, cálculos ou produtos.
        Contexto RAG adicional pode ser fornecido junto com a pergunta ou dentro das respostas das funções.
        Use esse contexto para enriquecer suas respostas quando for relevante.
        Responda em português de forma clara e objetiva.
        Se nenhuma função for necessária, responda diretamente.
        """;

    public static Kernel Create(string apiKey, IPluginRagService rag, string modelId)
    {
        var builder = Kernel.CreateBuilder();

#pragma warning disable SKEXP0010
        builder.AddOpenAIChatCompletion(modelId, GroqEndpoint, apiKey);
#pragma warning restore SKEXP0010

        var kernel = builder.Build();

        kernel.ImportPluginFromObject(new WeatherPlugin(rag), "Weather");
        kernel.ImportPluginFromObject(new TimePlugin(rag), "Time");
        kernel.ImportPluginFromObject(new CalculatorPlugin(rag), "Calculator");
        kernel.ImportPluginFromObject(new ProductPlugin(rag), "Products");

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
