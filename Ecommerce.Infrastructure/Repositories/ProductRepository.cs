using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;
using Ecommerce.Infrastructure.Persistence.PostgreSQL;

namespace Ecommerce.Infrastructure.Repositories
{
    public class ProductRepository(PostgreDbContext context): BaseRepository<PostgreDbContext,Product>(context),IProductRepository
    {
    }
}
