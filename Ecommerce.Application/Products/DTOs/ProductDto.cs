namespace Ecommerce.Application.Products.DTOs
{
    public record ProductDto
    {
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
