using Ecommerce.Application.Products.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Application.Common
{
    public static class AutoMapperExtension
    {
        public static IServiceCollection AddApplicationMappings(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(ProductProfile).Assembly);
            return services;
        }
    }
}
