using Mediator;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportModuleStatus;

public sealed class ReportModuleStatusCommandHandler(IDeviceRepository devices, IModuleStatusRepository statuses, IUnitOfWork unitOfWork)
    : ICommandHandler<ReportModuleStatusCommand, Result<ModuleStatusDto>>
{
    private const int MaxErrorLength = 2000;

    public async ValueTask<Result<ModuleStatusDto>> Handle(ReportModuleStatusCommand command, CancellationToken cancellationToken)
    {
        if (!await devices.ExistsByIdAsync(command.DeviceId, cancellationToken))
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var status = await statuses.GetAsync(command.DeviceId, command.Key, cancellationToken);
        if (status is null)
        {
            status = new ModuleStatus { DeviceId = command.DeviceId, Key = command.Key };
            await statuses.AddAsync(status, cancellationToken);
        }

        // A report carries either a success or an error; what it does not carry stays as it was.
        var report = command.Status;
        status.Supported = report.Supported;
        status.LastSuccessAt = report.LastSuccessAt ?? status.LastSuccessAt;
        if (report.LastErrorAt is not null)
        {
            status.LastErrorAt = report.LastErrorAt;
            status.LastError = report.LastError is { Length: > MaxErrorLength } ? report.LastError[..MaxErrorLength] : report.LastError;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new ModuleStatusDto(status.Key, status.Supported, status.LastSuccessAt, status.LastErrorAt, status.LastError);
    }
}
