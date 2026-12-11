using Mediator;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.GetPendingRuns;

/// <summary>
/// The runs a device was told to start but never claimed, for example because the connection dropped as the command was sent.
/// Only recent ones: an old run is not what the user wants any more, and the sweep fails it.
/// </summary>
public sealed class GetPendingRunsQueryHandler(IDeviceRepository devices, IEnumerable<IJobRunRepository> runRepositories, TimeProvider timeProvider)
    : IQueryHandler<GetPendingRunsQuery, Result<List<RunJobMessage>>>
{
    public static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(5);

    public async ValueTask<Result<List<RunJobMessage>>> Handle(GetPendingRunsQuery query, CancellationToken cancellationToken)
    {
        if (!await devices.ExistsByIdAsync(query.DeviceId, cancellationToken))
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {query.DeviceId} was not found.");
        }

        var createdAfter = timeProvider.GetUtcNow().UtcDateTime - MaxAge;
        var pending = new List<RunJobMessage>();
        foreach (var runs in runRepositories)
        {
            pending.AddRange((await runs.GetPendingAsync(query.DeviceId, createdAfter, cancellationToken)).Select(run => new RunJobMessage(run.Id, runs.Key)));
        }

        return pending;
    }
}
