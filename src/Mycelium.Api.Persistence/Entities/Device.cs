namespace Mycelium.Api.Persistence.Entities;

public class Device
{
    public static readonly TimeSpan OnlineWindow = TimeSpan.FromMinutes(2);

    public int Id { get; init; }
    public int OrganisationId { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime LastActive { get; set; }
    public required string Name { get; set; }
    public string? RefreshToken { get; set; }

    public DeviceInformation DeviceInformation { get; set; } = new();
    public DeviceSecurity DeviceSecurity { get; set; } = new();
    public List<DeviceDisk> Disks { get; set; } = [];
    public List<DeviceSoftware> Software { get; set; } = [];

    public static Device Register(string name, string refreshToken, DateTime utcNow) => new()
    {
        Name = name,
        RefreshToken = refreshToken,
        CreatedOn = utcNow,
        LastActive = utcNow
    };

    public bool IsOnline(DateTime utcNow) => LastActive >= utcNow - OnlineWindow;

    public void RecordPing(DateTime utcNow) => LastActive = utcNow;

    public bool HasRefreshToken(string refreshToken) => RefreshToken == refreshToken;

    public void RotateRefreshToken(string refreshToken) => RefreshToken = refreshToken;

    public void UpdateInformation(string? deviceName, DeviceInformation information)
    {
        Name = deviceName ?? Name;
        DeviceInformation.OsName = information.OsName;
        DeviceInformation.OsVersion = information.OsVersion;
        DeviceInformation.Version = information.Version;
        DeviceInformation.ProductName = information.ProductName;
        DeviceInformation.Processor = information.Processor;
        DeviceInformation.InstalledRam = information.InstalledRam;
        DeviceInformation.GraphicsCard = information.GraphicsCard;
        DeviceInformation.Manufacturer = information.Manufacturer;
    }

    public void UpdateSecurity(DeviceSecurity security)
    {
        DeviceSecurity.LastScan = security.LastScan;
        DeviceSecurity.Duration = security.Duration;
        DeviceSecurity.AntivirusEnabled = security.AntivirusEnabled;
        DeviceSecurity.LastAntivirusUpdate = security.LastAntivirusUpdate;
        DeviceSecurity.LastAntispywareUpdate = security.LastAntispywareUpdate;
        DeviceSecurity.RealTimeProtectionEnabled = security.RealTimeProtectionEnabled;
        DeviceSecurity.NisEnabled = security.NisEnabled;
        DeviceSecurity.TamperProtectionEnabled = security.TamperProtectionEnabled;
        DeviceSecurity.AntispywareEnabled = security.AntispywareEnabled;
        DeviceSecurity.IsVirtualMachine = security.IsVirtualMachine;
        DeviceSecurity.DomainFirewallEnabled = security.DomainFirewallEnabled;
        DeviceSecurity.PrivateFirewallEnabled = security.PrivateFirewallEnabled;
        DeviceSecurity.PublicFirewallEnabled = security.PublicFirewallEnabled;
    }

    public void ReportDisks(IReadOnlyCollection<DeviceDisk> reported)
    {
        var reportedNames = reported.Select(disk => disk.Name).ToHashSet();
        Disks.RemoveAll(disk => !reportedNames.Contains(disk.Name));

        foreach (var report in reported)
        {
            var disk = Disks.FirstOrDefault(existing => existing.Name == report.Name);
            if (disk is null)
            {
                Disks.Add(new DeviceDisk
                {
                    Name = report.Name,
                    Size = report.Size,
                    IsOsDisk = report.IsOsDisk,
                    Used = report.Used,
                    HealthStatus = report.HealthStatus
                });
                continue;
            }

            disk.Size = report.Size;
            disk.IsOsDisk = report.IsOsDisk;
            disk.Used = report.Used;
            disk.HealthStatus = report.HealthStatus;
        }
    }

    public void ReportSoftware(IEnumerable<string> names)
    {
        foreach (var name in names)
        {
            if (Software.All(software => software.Name != name))
            {
                Software.Add(new DeviceSoftware { Name = name });
            }
        }
    }
}
