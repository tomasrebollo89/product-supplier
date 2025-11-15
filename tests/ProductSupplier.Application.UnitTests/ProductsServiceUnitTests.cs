using Moq;
using Microsoft.Extensions.Logging;
using ProductSupplier.Application.Dtos.Requests;
using ProductSupplier.Application.Services;
using ProductSupplier.Domain.Persistence;
using ProductSupplier.Domain.Models;

public class ProductsServiceTests
{
    private readonly Mock<IProductsRepository> _mockRepository;
    private readonly Mock<ILogger<ProductsService>> _mockLogger;
    private readonly ProductsService _service;

    public ProductsServiceTests()
    {
        // Setup mocks for dependencies
        _mockRepository = new Mock<IProductsRepository>();
        _mockLogger = new Mock<ILogger<ProductsService>>();
        
        // Instantiate the service with the mocked dependencies
        _service = new ProductsService(_mockRepository.Object, _mockLogger.Object);
    }

    // --- Tests for GetByIdAsync ---

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenFound()
    {
        // Arrange
        long productId = 101;
        var domainProduct = new Product 
        { 
            Id = productId, 
            Name = "Test Product", 
            Price = 50.0M 
        };
        
        // Setup repository to return the product
        _mockRepository
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(domainProduct);

        // Act
        var result = await _service.GetByIdAsync(productId, CancellationToken.None);

        // Assert
        // Check if the result is not null and the mapping is correct
        Assert.NotNull(result);
        Assert.NotNull(result.Product);
        Assert.Equal(productId, result.Product.Id);
        Assert.Equal("Test Product", result.Product.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowKeyNotFoundException_WhenNotFound()
    {
        // Arrange
        long productId = 999;
        
        // Setup repository to return null
        _mockRepository
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product)null);

        // Act & Assert
        // The service should throw KeyNotFoundException
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetByIdAsync(productId, CancellationToken.None));
        
        // Ensure no logging happened for non-critical flow
        _mockLogger.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Error),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldLogErrorAndRethrow_OnRepositoryException()
    {
        // Arrange
        long productId = 101;
        var exception = new InvalidOperationException("DB connection failed.");
        
        // Setup repository to throw an exception
        _mockRepository
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act & Assert
        // The exception should be rethrown by the service
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetByIdAsync(productId, CancellationToken.None));

        // Assert Logger was called with Error level
        _mockLogger.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Error),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.Is<Exception>(ex => ex == exception),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
            Times.Once);
    }

    // --- Tests for GetByIdsAsync ---

    [Fact]
    public async Task GetByIdsAsync_ShouldReturnFilteredProducts_WhenFound()
    {
        // Arrange
        var request = new GetProductsByIdsRequestDto { ProductIds = new List<long> { 1, 2, 3 } };
        var domainProducts = new List<Product>
        {
            new Product { Id = 1, Name = "P1" },
            new Product { Id = 3, Name = "P3" } // Note: ID 2 was filtered by the mock repo
        };

        // Setup repository to return a filtered list
        _mockRepository
            .Setup(r => r.GetByIdsAsync(request.ProductIds, It.IsAny<CancellationToken>()))
            .ReturnsAsync(domainProducts);

        // Act
        var result = await _service.GetByIdsAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Products.Count);
        Assert.Contains(result.Products, p => p.Id == 1);
        Assert.DoesNotContain(result.Products, p => p.Id == 2); // ID 2 was requested but not returned by mock repo
    }

    [Fact]
    public async Task GetByIdsAsync_ShouldReturnEmptyList_WhenNoProductsFound()
    {
        // Arrange
        var request = new GetProductsByIdsRequestDto { ProductIds = new List<long> { 999, 1000 } };
        
        // Setup repository to return an empty list or null
        _mockRepository
            .Setup(r => r.GetByIdsAsync(request.ProductIds, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        // Act
        var result = await _service.GetByIdsAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Products);
    }

    [Fact]
    public async Task GetByIdsAsync_ShouldReturnEmptyList_WhenRepositoryReturnsNull()
    {
        // Arrange
        var request = new GetProductsByIdsRequestDto { ProductIds = new List<long> { 999, 1000 } };
        
        // Setup repository to return null
        _mockRepository
            .Setup(r => r.GetByIdsAsync(request.ProductIds, It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<Product>)null);

        // Act
        var result = await _service.GetByIdsAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Products);
    }

    [Fact]
    public async Task GetByIdsAsync_ShouldLogErrorAndRethrow_OnRepositoryException()
    {
        // Arrange
        var request = new GetProductsByIdsRequestDto { ProductIds = new List<long> { 1 } };
        var exception = new Exception("Timeout occurred.");
        
        // Setup repository to throw an exception
        _mockRepository
            .Setup(r => r.GetByIdsAsync(request.ProductIds, It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act & Assert
        // The exception should be rethrown by the service
        await Assert.ThrowsAsync<Exception>(
            () => _service.GetByIdsAsync(request, CancellationToken.None));

        // Assert Logger was called with Error level
        _mockLogger.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Error),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.Is<Exception>(ex => ex == exception),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
            Times.Once);
    }
}