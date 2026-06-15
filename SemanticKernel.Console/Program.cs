using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SemanticKernel.Application;
using SemanticKernel.Application.Chat;
using SemanticKernel.Infrastructure;

const string exitCommand = "sair";

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddSemanticKernelApplication();
builder.Services.AddSemanticKernelInfrastructure(builder.Configuration);

using var host = builder.Build();
await host.StartAsync();

var chatService = host.Services.GetRequiredService<ChatApplicationService>();

Console.WriteLine("=== Semantic Kernel + Groq - Function Calling + RAG ===");
Console.WriteLine();
Console.WriteLine("Funções disponíveis para teste:");
Console.WriteLine("  • Clima     → \"Qual o tempo em São Paulo?\"");
Console.WriteLine("  • Horário   → \"Que horas são em Tokyo?\"");
Console.WriteLine("  • Cálculo   → \"Quanto é 150 dividido por 3?\"");
Console.WriteLine("  • Produtos  → \"Qual o preço do Mouse Wireless?\" / \"Liste os produtos\"");
Console.WriteLine();
Console.WriteLine($"Provider: {chatService.ProviderName} | Modelo: {chatService.ModelId}");
Console.WriteLine($"Digite '{exitCommand}' para encerrar.");
Console.WriteLine();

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

    try
    {
        var reply = await chatService.SendMessageAsync("console-session", input);
        Console.WriteLine();
        Console.WriteLine($"Assistente: {reply}");
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"Erro: {ex.Message}");
        Console.WriteLine();
    }
}

await host.StopAsync();
