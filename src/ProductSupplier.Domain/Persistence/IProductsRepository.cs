using ProductSupplier.Domain.Models;

namespace ProductSupplier.Domain.Persistence
{
    public interface IProductsRepository
    {
        Task<Product> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<List<Product>> GetByIdsAsync(List<long> id, CancellationToken cancellationToken);
    }
}