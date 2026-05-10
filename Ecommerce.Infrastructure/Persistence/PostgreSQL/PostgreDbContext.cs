using Ecommerce.Application.Common;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.PostgreSQL
{
    public class PostgreDbContext : DbContext, IApplicationDbContext
    {
        public PostgreDbContext(){}
        public PostgreDbContext(DbContextOptions<PostgreDbContext> options)
    : base(options) { }

        public DbSet<Product> Products => Set<Product>();
    }
}
