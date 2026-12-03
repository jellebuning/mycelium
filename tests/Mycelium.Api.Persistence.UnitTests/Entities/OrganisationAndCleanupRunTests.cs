using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.UnitTests.Entities;

public class OrganisationAndCleanupRunTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    [Test]
    public void Organisation_CreateFor_StartsWithTheFirstUserAndAFreshHash()
    {
        var user = User.Register("alice@example.com", "hash", "SECRET");

        var organisation = Organisation.CreateFor(user);

        Assert.That(organisation.Users, Is.EqualTo(new[] { user }));
        Assert.That(organisation.Hash, Is.Not.EqualTo(Guid.Empty));
        Assert.That(Organisation.CreateFor(user).Hash, Is.Not.EqualTo(organisation.Hash));
    }

    [Test]
    public void Organisation_AddDevice_AttachesTheDevice()
    {
        var organisation = Organisation.CreateFor(User.Register("alice@example.com", "hash", "SECRET"));
        var device = Device.Register("Laptop", "refresh", Now);

        organisation.AddDevice(device);

        Assert.That(organisation.Devices, Is.EqualTo(new[] { device }));
    }

    [Test]
    public void DiskCleanupRun_Totals_AreTheSumOfTheTargets()
    {
        var run = new DiskCleanupRun
        {
            Targets =
            [
                new DiskCleanupRunTarget { Target = "/tmp", BytesFreed = 100, FilesDeleted = 3, FilesSkipped = 1 },
                new DiskCleanupRunTarget { Target = "/var/tmp", BytesFreed = 50, FilesDeleted = 2, FilesSkipped = 0 }
            ]
        };

        Assert.That(run.BytesFreed, Is.EqualTo(150));
        Assert.That(run.FilesDeleted, Is.EqualTo(5));
        Assert.That(run.FilesSkipped, Is.EqualTo(1));
    }

    [Test]
    public void DiskCleanupRun_WithoutTargets_HasZeroTotals()
    {
        var run = new DiskCleanupRun();

        Assert.That(run.BytesFreed, Is.Zero);
        Assert.That(run.FilesDeleted, Is.Zero);
        Assert.That(run.FilesSkipped, Is.Zero);
    }
}
