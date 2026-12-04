namespace Mycelium.Api.Persistence.Entities;

/// <summary>Organisation default for what runs on a device and when.</summary>
public class JobDefinition
{
    public int Id { get; set; }
    public int OrganisationId { get; set; }
    public required string Key { get; set; }
    public JobKind Kind { get; set; }
    public JobTriggers Triggers { get; set; }

    /// <summary>Five-field cron expression, evaluated in the device's local time zone. Used when <see cref="JobTriggers.Scheduled"/> is set.</summary>
    public string? Cron { get; set; }

    public int TimeoutSeconds { get; set; }
    public bool Enabled { get; set; }
}
