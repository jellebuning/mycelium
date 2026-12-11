using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Features.Jobs.Catalog;

/// <summary>A built-in collector or job and the default definition an organisation starts with.</summary>
public sealed record JobCatalogEntry(string Key, JobKind Kind, JobTriggers Triggers, string? Cron, int TimeoutSeconds);
