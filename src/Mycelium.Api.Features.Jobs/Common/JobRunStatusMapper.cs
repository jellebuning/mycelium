using Mycelium.Api.Persistence.Entities;
using ContractStatus = Mycelium.Contracts.Dto.Device.Jobs.JobRunStatus;

namespace Mycelium.Api.Features.Jobs.Common;

public static class JobRunStatusMapper
{
    extension(ContractStatus status)
    {
        public JobRunStatus ToEntity() => status switch
        {
            ContractStatus.Pending => JobRunStatus.Pending,
            ContractStatus.Running => JobRunStatus.Running,
            ContractStatus.Succeeded => JobRunStatus.Succeeded,
            ContractStatus.Failed => JobRunStatus.Failed,
            ContractStatus.TimedOut => JobRunStatus.TimedOut,
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };
    }
}
