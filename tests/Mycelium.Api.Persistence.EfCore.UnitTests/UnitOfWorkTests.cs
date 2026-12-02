using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.UnitTests;

public class UnitOfWorkTests
{
    [Test]
    public async Task SaveChangesAsync_PersistsChangesMadeThroughSeveralRepositoriesAtOnce()
    {
        var database = new TestDatabase();
        await using var context = database.CreateContext();
        var organisations = new OrganisationRepository(context);
        var runs = new DiskCleanupRunRepository(context);
        await organisations.AddAsync(new Organisation { Hash = Guid.NewGuid() });
        await runs.AddAsync(new DiskCleanupRun { DeviceId = 1, StartedAt = DateTime.UtcNow, CompletedAt = DateTime.UtcNow });

        var saved = await new UnitOfWork(context).SaveChangesAsync();

        await using var verify = database.CreateContext();
        Assert.That(saved, Is.EqualTo(2));
        Assert.That(await verify.Organisations.CountAsync(), Is.EqualTo(1));
        Assert.That(await verify.DiskCleanupRuns.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task SaveChangesAsync_WithoutChanges_SavesNothing()
    {
        await using var context = new TestDatabase().CreateContext();

        Assert.That(await new UnitOfWork(context).SaveChangesAsync(), Is.Zero);
    }
}
