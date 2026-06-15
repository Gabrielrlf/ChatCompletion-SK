using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernel.Plugins;

public sealed class ProductPlugin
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
    public string ListProducts()
    {
        var lines = Catalog.Select(p => $"- {p.Name}: R$ {p.Price:F2} (estoque: {p.Stock})");
        return "Produtos disponíveis:\n" + string.Join("\n", lines);
    }

    [KernelFunction("get_product_price")]
    [Description("Consulta o preço e estoque de um produto específico pelo nome.")]
    public string GetProductPrice(
        [Description("Nome do produto, por exemplo: Notebook Pro, Mouse Wireless")] string productName)
    {
        var product = Catalog.FirstOrDefault(p =>
            p.Name.Contains(productName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (product is null)
        {
            var available = string.Join(", ", Catalog.Select(p => p.Name));
            return $"Produto '{productName}' não encontrado. Produtos: {available}.";
        }

        return $"{product.Name}: R$ {product.Price:F2} (estoque: {product.Stock} unidades).";
    }
}
