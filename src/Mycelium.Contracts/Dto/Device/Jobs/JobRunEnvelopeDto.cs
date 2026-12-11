namespace Mycelium.Contracts.Dto.Device.Jobs;

/// <summary>Shared envelope of every typed job result.</summary>
public sealed record JobRunEnvelopeDto(
    int? RunId,
    JobRunStatus Status,
    DateTime StartedAt,
    DateTime CompletedAt,
    string? Error);
