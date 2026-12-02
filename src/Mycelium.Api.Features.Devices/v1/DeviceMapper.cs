using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DTO.Device.DiskCleanup;
using Mycelium.Contracts.DTO.Device.Disks;
using Mycelium.Contracts.DTO.Device.Information;
using Mycelium.Contracts.DTO.Device.Security;
using Mycelium.Contracts.DTO.Device.Software;
using DeviceEntity = Mycelium.Api.Persistence.Entities.Device;

namespace Mycelium.Api.Features.Devices.v1;

internal static class DeviceMapper
{
    public static InformationDto ToInformationDto(this DeviceEntity device) => new()
    {
        DeviceName = device.Name,
        OsName = device.DeviceInformation.OsName,
        OsVersion = device.DeviceInformation.OsVersion,
        Version = device.DeviceInformation.Version,
        ProductName = device.DeviceInformation.ProductName,
        Processor = device.DeviceInformation.Processor,
        InstalledRam = device.DeviceInformation.InstalledRam,
        GraphicsCard = device.DeviceInformation.GraphicsCard,
        Manufacturer = device.DeviceInformation.Manufacturer
    };

    public static SecurityDto ToDto(this DeviceSecurity security) => new()
    {
        LastSecurityScanDto = new LastSecurityScanDto
        {
            LastScan = security.LastScan,
            Duration = security.Duration
        },
        AntivirusEnabled = security.AntivirusEnabled,
        LastAntivirusUpdate = security.LastAntivirusUpdate,
        LastAntispywareUpdate = security.LastAntispywareUpdate,
        RealTimeProtectionEnabled = security.RealTimeProtectionEnabled,
        NisEnabled = security.NisEnabled,
        TamperProtectionEnabled = security.TamperProtectionEnabled,
        AntispywareEnabled = security.AntispywareEnabled,
        IsVirtualMachine = security.IsVirtualMachine,
        FirewallSettingsDto = new FirewallSettingsDto
        {
            DomainFirewallEnabled = security.DomainFirewallEnabled,
            PrivateFirewallEnabled = security.PrivateFirewallEnabled,
            PublicFirewallEnabled = security.PublicFirewallEnabled
        }
    };

    public static DiskDto ToDto(this DeviceDisk disk) => new()
    {
        Name = disk.Name,
        IsOsDisk = disk.IsOsDisk,
        Used = disk.Used,
        Size = disk.Size,
        HealthStatus = disk.HealthStatus
    };

    public static SoftwareDto ToDto(this DeviceSoftware software) => new() { Name = software.Name };

    public static DiskCleanupRunDto ToDto(this DiskCleanupRun run) => new(
        run.Id,
        run.DeviceId,
        run.StartedAt,
        run.CompletedAt,
        run.BytesFreed,
        run.FilesDeleted,
        run.FilesSkipped,
        run.Targets.Select(target => new DiskCleanupTargetDto(target.Target, target.BytesFreed, target.FilesDeleted, target.FilesSkipped)).ToList(),
        run.Errors is null ? [] : run.Errors.Split(Environment.NewLine).ToList());
}
