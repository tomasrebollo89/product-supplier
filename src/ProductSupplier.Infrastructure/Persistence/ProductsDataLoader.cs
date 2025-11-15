using System.Text.Json;
using ProductSupplier.Domain.Models;

namespace ProductSupplier.Infrastructure.Persistence;

public class ProductsDataLoader
{
    private const string ProductsFilePath = "DummyData/products.json";
    private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
    public async Task<Dictionary<long, Product>> LoadDataAsync(CancellationToken cancellationToken = default)
    {
        var allProducts = await LoadProductsFromFileAsync(cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();
        
        // Convert to dictionary for easier access by ID
        if (allProducts != null)
        {
            return allProducts.ToDictionary(p => p.Id);
        }
        return new Dictionary<long, Product>();
    }

    private async Task<List<Product>> LoadProductsFromFileAsync(CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync(ProductsFilePath, cancellationToken);
        var products = JsonSerializer.Deserialize<List<Product>>(json, jsonOptions);
        return products ?? new List<Product>();
    }
}