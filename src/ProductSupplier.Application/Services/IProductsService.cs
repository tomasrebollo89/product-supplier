using ProductSupplier.Application.Dtos.Requests;
using ProductSupplier.Application.Dtos.Responses;

namespace ProductSupplier.Application.Services
{
    public interface IProductsService
    {
        Task<GetProductByIdResponseDto> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<GetProductsByIdsResponseDto> GetByIdsAsync(GetProductsByIdsRequestDto request, CancellationToken cancellationToken);
    }
}