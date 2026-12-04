using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Abstractions.Jobs;

/// <param name="RunId">Run created by the API, or null for runs started by startup/interval triggers.</param>
/// <param name="StartedAt">UTC start of this run.</param>
public sealed record JobContext(int? RunId, DateTime StartedAt, IDeviceApiClient Api, TimeProvider Clock);
