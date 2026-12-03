using Mycelium.Api.Persistence.Abstractions;

namespace Mycelium.Api.Persistence.EfCore;

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
