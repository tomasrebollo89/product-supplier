namespace ProductSupplier.Application.Dtos
{
    public record ProductDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Rating { get; set; }
        public string Specifications { get; set; }
    }
}
