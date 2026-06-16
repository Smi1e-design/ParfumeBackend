using PerfumeShop.Application.Common.Interfaces;

namespace PerfumeShop.Infrastructure.Persistence;

public sealed class UnitOfWork(PerfumeShopDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
