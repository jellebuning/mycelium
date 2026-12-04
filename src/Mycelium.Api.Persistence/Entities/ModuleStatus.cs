namespace Mycelium.Api.Persistence.Entities;

/// <summary>Small status a device reports per module: supported on its OS, last success, last error.</summary>
public class ModuleStatus
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
    public required string Key { get; set; }
    public bool Supported { get; set; }
    public DateTime? LastSuccessAt { get; set; }
    public DateTime? LastErrorAt { get; set; }
    public string? LastError { get; set; }
}
