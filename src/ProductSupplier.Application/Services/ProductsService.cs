using Microsoft.Extensions.Logging;
using ProductSupplier.Application.Dtos;
using ProductSupplier.Application.Dtos.Requests;
using ProductSupplier.Application.Dtos.Responses;
using ProductSupplier.Domain.Persistence;

namespace ProductSupplier.Application.Services
{
    public class ProductsService : IProductsService
    {
        private readonly IProductsRepository productsRepository;
        private readonly ILogger<ProductsService> logger;

        public ProductsService(IProductsRepository productsRepository, ILogger<ProductsService> logger)
        {
            this.productsRepository = productsRepository; 
            this.logger = logger;   
        }

        public async Task<GetProductByIdResponseDto> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var product = await productsRepository.GetByIdAsync(id, cancellationToken);

                // If product is not found, throw KeyNotFoundException so the exception handler can return 404
                if (product == null)
                {
                    throw new KeyNotFoundException($"Product with ID {id} not found.");
                }

                return new GetProductByIdResponseDto
                {
                    Product = new ProductDto
                    {
                        Id = product.Id,
                        Name = product.Name,
                        ImageUrl = product.ImageUrl,
                        Description = product.Description,
                        Price = product.Price,
                        Rating = product.Rating,
                        Specifications = product.Specifications
                    }
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving product by ID.");
                throw;
            }
        }

        public async Task<GetProductsByIdsResponseDto> GetByIdsAsync(GetProductsByIdsRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var products = await productsRepository.GetByIdsAsync(request.ProductIds, cancellationToken);

                // If no products are found, return an empty list
                if (products == null || products.Count == 0)
                {
                    return new GetProductsByIdsResponseDto
                    {
                        Products = new List<ProductDto>()
                    };
                }

                return new GetProductsByIdsResponseDto
                {
                    Products = products.Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        ImageUrl = p.ImageUrl,
                        Description = p.Description,
                        Price = p.Price,
                        Rating = p.Rating,
                        Specifications = p.Specifications
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving products by IDs.");
                throw;
            }
        }
    }
}