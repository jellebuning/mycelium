using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.GetDeviceJobs;

public sealed record GetDeviceJobsQuery(int DeviceId) : IQuery<Result<List<JobDefinitionDto>>>;
