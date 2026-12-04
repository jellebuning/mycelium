using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Features.Jobs.Catalog;

/// <summary>
/// The built-in modules. Modules are built into the worker, so what can run is fixed here; whether and when
/// it runs is the stored definition (organisation default, optionally overridden per device).
/// </summary>
public static class JobCatalog
{
    private const JobTriggers StartupAndSchedule = JobTriggers.OnStartup | JobTriggers.Scheduled;

    public static IReadOnlyList<JobCatalogEntry> Entries { get; } =
    [
        new("disk", JobKind.Collector, StartupAndSchedule, "*/10 * * * *", 60),
        new("device-info", JobKind.Collector, StartupAndSchedule, "*/5 * * * *", 60),
        new("security-info", JobKind.Collector, StartupAndSchedule, "*/3 * * * *", 120),
        new("software", JobKind.Collector, StartupAndSchedule, "*/30 * * * *", 300),
        new("disk-cleanup", JobKind.Job, JobTriggers.OnCommand, null, 1800),
        new("restart", JobKind.Job, JobTriggers.OnCommand, null, 60),
        new("remote-access", JobKind.Job, JobTriggers.OnCommand, null, 120),
        new("security-scan", JobKind.Job, JobTriggers.OnCommand, null, 3600),
        new("time-sync", JobKind.Job, JobTriggers.OnStartup, null, 120)
    ];

    public static JobCatalogEntry? Find(string key) => Entries.FirstOrDefault(entry => entry.Key == key);
}
