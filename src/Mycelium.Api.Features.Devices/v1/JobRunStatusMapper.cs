using Mycelium.Api.Persistence.Entities;
using ContractStatus = Mycelium.Contracts.Dto.Device.Jobs.JobRunStatus;

namespace Mycelium.Api.Features.Devices.v1;

public static class JobRunStatusMapper
{
    extension(JobRunStatus status)
    {
        public ContractStatus ToDto() => status switch
        {
            JobRunStatus.Pending => ContractStatus.Pending,
            JobRunStatus.Running => ContractStatus.Running,
            JobRunStatus.Succeeded => ContractStatus.Succeeded,
            JobRunStatus.Failed => ContractStatus.Failed,
            JobRunStatus.TimedOut => ContractStatus.TimedOut,
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };
    }
}
