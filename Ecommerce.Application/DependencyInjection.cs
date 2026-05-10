using Ecommerce.Application.Common;
using Ecommerce.Application.Products.Cash;
using Ecommerce.Application.Products.Command;
using Ecommerce.Application.Products.Validation;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationDI(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;
            services.AddApplicationMappings();
            services.AddMediatR(cfg =>
              cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly));
            services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }
    }
}
