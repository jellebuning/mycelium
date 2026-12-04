namespace Mycelium.Contracts.Dto.Device.Jobs;

/// <summary>What a successful job sends to its typed endpoint: the run envelope plus the job's own result.</summary>
public sealed record JobRunReportDto<TResult>(int? RunId, DateTime StartedAt, DateTime CompletedAt, TResult Result);
