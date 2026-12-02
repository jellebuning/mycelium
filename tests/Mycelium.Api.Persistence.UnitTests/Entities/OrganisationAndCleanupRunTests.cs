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
    public void DiskCleanupRun_Record_SumsTheTargetsAndKeepsThem()
    {
        var run = DiskCleanupRun.Record(
            7,
            Now,
            Now.AddMinutes(2),
            [
                new DiskCleanupRunTarget { Target = "/tmp", BytesFreed = 100, FilesDeleted = 3, FilesSkipped = 1 },
                new DiskCleanupRunTarget { Target = "/var/tmp", BytesFreed = 50, FilesDeleted = 2, FilesSkipped = 0 }
            ],
            []);

        Assert.That(run.DeviceId, Is.EqualTo(7));
        Assert.That(run.StartedAt, Is.EqualTo(Now));
        Assert.That(run.CompletedAt, Is.EqualTo(Now.AddMinutes(2)));
        Assert.That(run.BytesFreed, Is.EqualTo(150));
        Assert.That(run.FilesDeleted, Is.EqualTo(5));
        Assert.That(run.FilesSkipped, Is.EqualTo(1));
        Assert.That(run.Targets.Select(target => target.Target), Is.EqualTo(new[] { "/tmp", "/var/tmp" }));
    }

    [Test]
    public void DiskCleanupRun_Record_WithoutErrors_HasNullErrors()
    {
        var run = DiskCleanupRun.Record(1, Now, Now, [], []);

        Assert.That(run.Errors, Is.Null);
        Assert.That(run.BytesFreed, Is.Zero);
    }

    [Test]
    public void DiskCleanupRun_Record_JoinsTheErrors()
    {
        var run = DiskCleanupRun.Record(1, Now, Now, [], ["first", "second"]);

        Assert.That(run.Errors, Is.EqualTo($"first{Environment.NewLine}second"));
    }
}
