namespace Mycelium.Api.Persistence.Entities;

/// <summary>Per-device override of an organisation default. A null value inherits the default.</summary>
public class DeviceJobOverride
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
    public required string Key { get; set; }
    public bool? Enabled { get; set; }
    public string? Cron { get; set; }
    public int? TimeoutSeconds { get; set; }
}
