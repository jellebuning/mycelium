namespace Mycelium.Api.Persistence.Entities;

/// <summary>The envelope every job run has, whatever its typed result looks like.</summary>
public interface IJobRun
{
    int Id { get; }
    int DeviceId { get; }
    JobRunStatus Status { get; set; }
    DateTime StartedAt { get; set; }
    DateTime? CompletedAt { get; set; }
    string? Error { get; set; }
}
