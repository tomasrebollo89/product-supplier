using ProductSupplier.Domain.Models;
using ProductSupplier.Domain.Persistence;

namespace ProductSupplier.Infrastructure.Persistence;

public class ProductsRepository : IProductsRepository
{
    private readonly Dictionary<long, Product> _products;
    public ProductsRepository(Dictionary<long, Product> products)
    {
        this._products = products;
    }

    public Task<Product> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        _products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }

    public Task<List<Product>> GetByIdsAsync(List<long> ids, CancellationToken cancellationToken)
    {
        var idSet = ids.ToHashSet();
        
        var result = _products.Values
            .Where(p => idSet.Contains(p.Id))
            .ToList();
            
        return Task.FromResult(result);
    }
}