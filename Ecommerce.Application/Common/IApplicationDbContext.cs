using Microsoft.EntityFrameworkCore;
namespace Ecommerce.Application.Common
{
    public interface IApplicationDbContext
    {
        DbSet<Ecommerce.Domain.Entities.Product> Products { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
