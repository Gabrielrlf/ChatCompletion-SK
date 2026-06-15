using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using SK = SemanticKernel.KernelFactory;

const string exitCommand = "sair";

Console.WriteLine("=== Semantic Kernel + Groq - Function Calling ===");
Console.WriteLine();
Console.WriteLine("Funções disponíveis para teste:");
Console.WriteLine("  • Clima     → \"Qual o tempo em São Paulo?\"");
Console.WriteLine("  • Horário   → \"Que horas são em Tokyo?\"");
Console.WriteLine("  • Cálculo   → \"Quanto é 150 dividido por 3?\"");
Console.WriteLine("  • Produtos  → \"Qual o preço do Mouse Wireless?\" / \"Liste os produtos\"");
Console.WriteLine();
Console.WriteLine($"Digite '{exitCommand}' para encerrar.");
Console.WriteLine();

var apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.Write("Informe sua Groq API Key: ");
    apiKey = Console.ReadLine();
}

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("API Key não informada. Encerrando.");
    return;
}

var modelId = Environment.GetEnvironmentVariable("GROQ_MODEL") ?? "llama-3.3-70b-versatile";
Console.WriteLine($"Provider: Groq | Modelo: {modelId}");
Console.WriteLine();

var kernel = SK.Create(apiKey, modelId);
var chatHistory = SK.CreateChatHistory();
var executionSettings = SK.CreateExecutionSettings();
var chatCompletion = kernel.GetRequiredService<IChatCompletionService>();

while (true)
{
    Console.Write("Você: ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    if (input.Equals(exitCommand, StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Até logo!");
        break;
    }

    chatHistory.AddUserMessage(input);

    try
    {
        var response = await chatCompletion.GetChatMessageContentAsync(
            chatHistory,
            executionSettings,
            kernel);

        chatHistory.Add(response);

        Console.WriteLine();
        Console.WriteLine($"Assistente: {response.Content}");
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"Erro: {ex.Message}");
        Console.WriteLine();
    }
}
