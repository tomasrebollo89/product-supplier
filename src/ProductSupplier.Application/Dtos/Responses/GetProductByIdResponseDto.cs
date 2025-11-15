namespace ProductSupplier.Application.Dtos.Responses
{
    public record GetProductByIdResponseDto
    {
        public ProductDto Product { get; set; }
    }
}