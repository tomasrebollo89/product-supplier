namespace ProductSupplier.Application.Dtos.Responses
{
    public record GetProductsByIdsResponseDto
    {
        public List<ProductDto> Products { get; set; }
    }
}