
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProductSupplier.API.Controllers;
using ProductSupplier.Application.Dtos;
using ProductSupplier.Application.Dtos.Requests;
using ProductSupplier.Application.Dtos.Responses;
using ProductSupplier.Application.Services;

public class ProductsControllerTests
{
    private readonly Mock<IProductsService> _mockService;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        // Setup mocks for IProductsService dependency
        _mockService = new Mock<IProductsService>();
        
        // Instantiate the controller with the mocked service
        _controller = new ProductsController(_mockService.Object);
    }

    // --- Tests for GetById ---

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenProductIsFound()
    {
        // Arrange
        long productId = 1;
        var mockResponse = new GetProductByIdResponseDto { /* Populate with mock data */ };
        
        // Setup service to return a valid response DTO
        _mockService
            .Setup(s => s.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockResponse);

        // Act
        var result = await _controller.GetById(productId, CancellationToken.None);

        // Assert
        // The controller should return an HTTP 200 OK status
        var okResult = Assert.IsType<OkObjectResult>(result);
        
        // Check if the returned object is the expected DTO
        Assert.IsType<GetProductByIdResponseDto>(okResult.Value);
    }

    [Fact]
    public async Task GetById_ShouldPropagateKeyNotFoundException_WhenProductNotFound()
    {
        // Arrange
        long productId = 999;
        
        // Setup service to throw KeyNotFoundException (to be caught by global middleware for 404)
        _mockService
            .Setup(s => s.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"Product with ID {productId} not found."));

        // Act & Assert
        // The controller should NOT handle the exception; it should allow it to propagate.
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _controller.GetById(productId, CancellationToken.None));
        
        // Note: The assertion confirms that the controller correctly abstains from handling 
        // the exception, relying on the global UseExceptionHandler middleware.
    }
    
    // --- Tests for GetByIds ---

    [Fact]
    public async Task GetByIds_ShouldReturnOkWithProducts_WhenProductsAreFound()
    {
        // Arrange
        var requestDto = new GetProductsByIdsRequestDto { ProductIds = new List<long> { 1, 2 } };
        var mockResponse = new GetProductsByIdsResponseDto 
        { 
            Products = new List<ProductDto> { /* Populate with mock data */ } 
        };
        
        // Setup service to return a list of products
        _mockService
            .Setup(s => s.GetByIdsAsync(requestDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockResponse);

        // Act
        var result = await _controller.GetByIds(requestDto, CancellationToken.None);

        // Assert
        // The controller should return an HTTP 200 OK status
        var okResult = Assert.IsType<OkObjectResult>(result);
        
        // Check if the returned object is the expected list DTO
        var responseDto = Assert.IsType<GetProductsByIdsResponseDto>(okResult.Value);
        Assert.NotNull(responseDto.Products);
    }
    
    [Fact]
    public async Task GetByIds_ShouldReturnOkWithEmptyList_WhenNoProductsAreFound()
    {
        // Arrange
        var requestDto = new GetProductsByIdsRequestDto { ProductIds = new List<long> { 999 } };
        var mockResponse = new GetProductsByIdsResponseDto 
        { 
            Products = new List<ProductDto>() // Service returns an empty list
        };
        
        // Setup service to return an empty list response
        _mockService
            .Setup(s => s.GetByIdsAsync(requestDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockResponse);

        // Act
        var result = await _controller.GetByIds(requestDto, CancellationToken.None);

        // Assert
        // API standard dictates returning 200 OK with an empty array/list DTO
        var okResult = Assert.IsType<OkObjectResult>(result);
        var responseDto = Assert.IsType<GetProductsByIdsResponseDto>(okResult.Value);
        Assert.Empty(responseDto.Products);
    }

    [Fact]
    public async Task GetByIds_ShouldPropagateException_OnServiceFailure()
    {
        // Arrange
        var requestDto = new GetProductsByIdsRequestDto { ProductIds = new List<long> { 1 } };
        var exception = new Exception("Database timeout.");
        
        // Setup service to throw a generic exception (to be caught by global middleware for 500)
        _mockService
            .Setup(s => s.GetByIdsAsync(requestDto, It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act & Assert
        // The controller should allow the exception to propagate
        await Assert.ThrowsAsync<Exception>(
            () => _controller.GetByIds(requestDto, CancellationToken.None));
    }
}