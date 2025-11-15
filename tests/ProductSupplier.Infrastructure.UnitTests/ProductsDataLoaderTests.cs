using System.Text.Json;
using ProductSupplier.Infrastructure.Persistence;

public class ProductsDataLoaderTests
{
    private const string DummyFilePath = "DummyData/products.json";
    
    // Test data representing valid JSON content for the repository.
    private const string ValidJsonContent = 
        @"[
            { ""id"": 1, ""name"": ""Test Prod 1"", ""price"": 10.0 },
            { ""id"": 2, ""name"": ""Test Prod 2"", ""price"": 20.0 }
        ]";
    
    // Test data representing an empty array.
    private const string EmptyJsonContent = "[]";

    public ProductsDataLoaderTests()
    {
        // Setup: Ensure the DummyData folder and a dummy file exist 
        // in the test execution directory for the file-reading simulation.
        // This is a common pattern when testing classes with hardcoded file paths.
        if (!Directory.Exists("DummyData"))
        {
            Directory.CreateDirectory("DummyData");
        }
        
        // Write the valid content to the dummy file for setup
        File.WriteAllText(DummyFilePath, ValidJsonContent);
    }
    
    // --- Tests for LoadDataAsync ---

    [Fact]
    public async Task LoadDataAsync_ShouldReturnDictionary_WhenFileIsValid()
    {
        // Arrange
        var loader = new ProductsDataLoader();

        // Act
        var result = await loader.LoadDataAsync(CancellationToken.None);

        // Assert
        // The data should be loaded and mapped to a Dictionary
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.True(result.ContainsKey(1));
        Assert.True(result.ContainsKey(2));
        Assert.Equal("Test Prod 1", result[1].Name);
    }

    [Fact]
    public async Task LoadDataAsync_ShouldReturnEmptyDictionary_WhenFileIsEmptyArray()
    {
        // Arrange
        // Temporarily write an empty array to the dummy file
        File.WriteAllText(DummyFilePath, EmptyJsonContent); 
        var loader = new ProductsDataLoader();

        // Act
        var result = await loader.LoadDataAsync(CancellationToken.None);

        // Assert
        // Should handle empty array gracefully and return an empty dictionary
        Assert.NotNull(result);
        Assert.Empty(result);
        
        // Cleanup: Restore valid content for other tests
        File.WriteAllText(DummyFilePath, ValidJsonContent);
    }
    
    [Fact]
    public async Task LoadDataAsync_ShouldThrowTaskCanceledException_WhenCancelledBeforeReading()
    {
        // Arrange
        var loader = new ProductsDataLoader();
        var cts = new CancellationTokenSource();
        
        // Cancel token immediately
        cts.Cancel(); 

        // Act & Assert
        // The framework should throw TaskCanceledException
        await Assert.ThrowsAsync<TaskCanceledException>(
            () => loader.LoadDataAsync(cts.Token));
    }
    
    [Fact]
    public async Task LoadDataAsync_ShouldThrowJsonException_WhenFileContentIsInvalid()
    {
        // Arrange
        // Write invalid JSON content (not an array)
        File.WriteAllText(DummyFilePath, "{ \"products\": [\"invalid\"] }");
        var loader = new ProductsDataLoader();

        // Act & Assert
        // Deserialization should fail and throw JsonException
        await Assert.ThrowsAsync<JsonException>(
            () => loader.LoadDataAsync(CancellationToken.None));

        // Cleanup: Restore valid content
        File.WriteAllText(DummyFilePath, ValidJsonContent);
    }
}