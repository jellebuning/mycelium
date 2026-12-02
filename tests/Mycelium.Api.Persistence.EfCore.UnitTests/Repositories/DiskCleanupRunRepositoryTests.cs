using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.UnitTests.Repositories;

public class DiskCleanupRunRepositoryTests
{
    [Test]
    public async Task AddAsync_IsOnlyPersistedWhenTheUnitOfWorkSaves()
    {
        var database = new TestDatabase();
        await using var context = database.CreateContext();
        var repository = new DiskCleanupRunRepository(context);

        await repository.AddAsync(DiskCleanupRun.Record(
            1,
            DateTime.UtcNow,
            DateTime.UtcNow,
            [new DiskCleanupRunTarget { Target = "/tmp", BytesFreed = 2048 }],
            []));

        await using (var beforeSave = database.CreateContext())
        {
            Assert.That(await beforeSave.DiskCleanupRuns.CountAsync(), Is.Zero);
        }

        await new UnitOfWork(context).SaveChangesAsync();

        await using var afterSave = database.CreateContext();
        Assert.That((await afterSave.DiskCleanupRuns.SingleAsync()).BytesFreed, Is.EqualTo(2048));
    }
}
