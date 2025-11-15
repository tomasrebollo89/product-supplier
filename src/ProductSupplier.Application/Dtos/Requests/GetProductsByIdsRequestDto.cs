namespace ProductSupplier.Application.Dtos.Requests
{
    public record GetProductsByIdsRequestDto
    {
        public List<long> ProductIds { get; set; }
    }
}
