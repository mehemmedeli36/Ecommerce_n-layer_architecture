using AutoMapper;
using Ecommerce.Application.Products.Command;
using Ecommerce.Application.Products.DTOs;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Products.Mapping
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductCommand, Product>().ForMember(p => p.CreatedAt, c => c.MapFrom(_ => DateTime.UtcNow)).
                ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(_ => false));
        }
    }
}
