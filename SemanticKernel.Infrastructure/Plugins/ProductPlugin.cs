using System.ComponentModel;
using Microsoft.SemanticKernel;
using SemanticKernel.Domain.Abstractions;

namespace SemanticKernel.Infrastructure.Plugins;

public sealed class ProductPlugin(IPluginRagService rag)
{
    private sealed record Product(string Name, decimal Price, int Stock);

    private static readonly Product[] Catalog =
    [
        new("Notebook Pro", 5499.90m, 12),
        new("Mouse Wireless", 129.90m, 45),
        new("Teclado Mecânico", 399.00m, 20),
        new("Monitor 27\"", 1899.00m, 8),
    ];

    [KernelFunction("list_products")]
    [Description("Lista todos os produtos disponíveis no catálogo com preço e estoque.")]
    public async Task<string> ListProducts(CancellationToken cancellationToken = default)
    {
        var ragContext = await rag.GetPluginContextAsync(
            "Products",
            "catálogo produtos preço estoque",
            cancellationToken: cancellationToken);

        var lines = Catalog.Select(product => $"- {product.Name}: R$ {product.Price:F2} (estoque: {product.Stock})");
        return AppendRagContext("Produtos disponíveis:\n" + string.Join("\n", lines), ragContext);
    }

    [KernelFunction("get_product_price")]
    [Description("Consulta o preço e estoque de um produto específico pelo nome.")]
    public async Task<string> GetProductPrice(
        [Description("Nome do produto, por exemplo: Notebook Pro, Mouse Wireless")] string productName,
        CancellationToken cancellationToken = default)
    {
        var ragContext = await rag.GetPluginContextAsync(
            "Products",
            $"{productName} preço especificações garantia",
            cancellationToken: cancellationToken);

        var product = Catalog.FirstOrDefault(item =>
            item.Name.Contains(productName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (product is null)
        {
            var available = string.Join(", ", Catalog.Select(item => item.Name));
            return AppendRagContext($"Produto '{productName}' não encontrado. Produtos: {available}.", ragContext);
        }

        return AppendRagContext(
            $"{product.Name}: R$ {product.Price:F2} (estoque: {product.Stock} unidades).",
            ragContext);
    }

    private static string AppendRagContext(string response, string? ragContext) =>
        string.IsNullOrWhiteSpace(ragContext) ? response : $"{response}\n\nContexto RAG (Products):\n{ragContext}";
}
