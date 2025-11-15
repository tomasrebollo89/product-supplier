using ProductSupplier.Domain.Models;
using ProductSupplier.Infrastructure.Persistence;

public class ProductsRepositoryTests
{
    // A shared collection of sample data to be used in tests
    private readonly Dictionary<long, Product> _sampleData;

    public ProductsRepositoryTests()
    {
        // Initialize the in-memory "database" (the Dictionary)
        _sampleData = new Dictionary<long, Product>
        {
            { 1, new Product { Id = 1, Name = "Laptop" } },
            { 2, new Product { Id = 2, Name = "Mouse" } },
            { 3, new Product { Id = 3, Name = "Keyboard" } }
        };
    }

    // --- Tests for GetByIdAsync ---

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenIdExists()
    {
        // Arrange
        var repository = new ProductsRepository(_sampleData);
        long existingId = 2;

        // Act
        var result = await repository.GetByIdAsync(existingId, CancellationToken.None);

        // Assert
        // The repository should return the product entity
        Assert.NotNull(result);
        Assert.Equal(existingId, result.Id);
        Assert.Equal("Mouse", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenIdDoesNotExist()
    {
        // Arrange
        var repository = new ProductsRepository(_sampleData);
        long nonExistentId = 99;

        // Act
        var result = await repository.GetByIdAsync(nonExistentId, CancellationToken.None);

        // Assert
        // The repository should return null if TryGetValue fails
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldNotThrowException_WhenCancellationTokenIsCancelled()
    {
        // Arrange
        var repository = new ProductsRepository(_sampleData);
        var cts = new CancellationTokenSource();
        cts.Cancel(); // Cancel the token immediately

        // Act
        // The method should not throw, as it immediately returns a completed Task
        var result = await repository.GetByIdAsync(1, cts.Token);

        // Assert
        // Verify the basic function worked, even though the token was cancelled.
        Assert.NotNull(result); 
    }

    // --- Tests for GetByIdsAsync ---

    [Fact]
    public async Task GetByIdsAsync_ShouldReturnAllProducts_WhenAllIdsExist()
    {
        // Arrange
        var repository = new ProductsRepository(_sampleData);
        var requestedIds = new List<long> { 1, 3 };

        // Act
        var result = await repository.GetByIdsAsync(requestedIds, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        // Verify the correct IDs are present
        Assert.Contains(result, p => p.Id == 1);
        Assert.Contains(result, p => p.Id == 3);
        Assert.DoesNotContain(result, p => p.Id == 2);
    }

    [Fact]
    public async Task GetByIdsAsync_ShouldReturnSubset_WhenSomeIdsDoNotExist()
    {
        // Arrange
        var repository = new ProductsRepository(_sampleData);
        // Request IDs 1 and 2 (exist) and 99 (non-existent)
        var requestedIds = new List<long> { 1, 99, 2 }; 

        // Act
        var result = await repository.GetByIdsAsync(requestedIds, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        // Only 2 products should be returned (1 and 2)
        Assert.Equal(2, result.Count); 
        Assert.Contains(result, p => p.Id == 1);
        Assert.Contains(result, p => p.Id == 2);
    }
    
    [Fact]
    public async Task GetByIdsAsync_ShouldReturnEmptyList_WhenNoIdsExist()
    {
        // Arrange
        var repository = new ProductsRepository(_sampleData);
        var requestedIds = new List<long> { 100, 101, 102 };

        // Act
        var result = await repository.GetByIdsAsync(requestedIds, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
    
    [Fact]
    public async Task GetByIdsAsync_ShouldHandleEmptyRequestedList()
    {
        // Arrange
        var repository = new ProductsRepository(_sampleData);
        var requestedIds = new List<long>();

        // Act
        var result = await repository.GetByIdsAsync(requestedIds, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
}