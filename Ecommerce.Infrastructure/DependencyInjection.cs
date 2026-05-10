using Ecommerce.Domain.Interfaces;
using Ecommerce.Infrastructure.Persistence.MSSQL;
using Ecommerce.Infrastructure.Persistence.PostgreSQL;
using Ecommerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastrucyureDI(this IServiceCollection services,IConfiguration configuration)
        {

            services.AddDbContext<PostgreDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("localPostreSql");
                options.UseNpgsql(connectionString);
            });

            services.AddDbContext<MSDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("localMsSql");
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
