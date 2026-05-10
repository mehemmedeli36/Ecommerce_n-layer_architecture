using Ecommerce.Domain.Abstraction;

namespace Ecommerce.Domain.Entities
{
    public class Product:Entity
    {
        public decimal Price { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
