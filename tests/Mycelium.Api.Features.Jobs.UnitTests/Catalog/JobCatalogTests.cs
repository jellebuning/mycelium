using Cronos;
using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Features.Jobs.UnitTests.Catalog;

public class JobCatalogTests
{
    [Test]
    public void Keys_AreUnique()
    {
        var keys = JobCatalog.Entries.Select(entry => entry.Key).ToList();

        Assert.That(keys, Is.Unique);
    }

    [Test]
    public void ScheduledEntries_HaveAValidCronExpression()
    {
        var scheduled = JobCatalog.Entries.Where(entry => entry.Triggers.HasFlag(JobTriggers.Scheduled)).ToList();

        Assert.That(scheduled, Is.Not.Empty);
        foreach (var entry in scheduled)
        {
            Assert.That(CronExpression.TryParse(entry.Cron!, CronFormat.Standard, out _), Is.True, entry.Key);
        }
    }

    [Test]
    public void EveryEntry_HasATimeoutAndATrigger()
    {
        foreach (var entry in JobCatalog.Entries)
        {
            Assert.That(entry.TimeoutSeconds, Is.GreaterThan(0), entry.Key);
            Assert.That(entry.Triggers, Is.Not.EqualTo(JobTriggers.None), entry.Key);
        }
    }

    [Test]
    public void Find_UnknownKey_ReturnsNull()
    {
        Assert.That(JobCatalog.Find("nope"), Is.Null);
        Assert.That(JobCatalog.Find("disk-cleanup")?.Kind, Is.EqualTo(JobKind.Job));
    }
}
