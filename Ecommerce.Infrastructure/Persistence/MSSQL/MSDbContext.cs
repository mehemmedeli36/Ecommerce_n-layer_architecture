using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.MSSQL
{
    public class MSDbContext:DbContext
    {
        public MSDbContext(DbContextOptions<MSDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
    }
}
