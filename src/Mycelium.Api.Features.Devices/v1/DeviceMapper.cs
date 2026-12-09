using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Contracts.Dto.Device.Software;
using DeviceEntity = Mycelium.Api.Persistence.Entities.Device;

namespace Mycelium.Api.Features.Devices.v1;

internal static class DeviceMapper
{
    extension(DeviceEntity device)
    {
        public InformationDto ToInformationDto() => new()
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
    }

    extension(DeviceSecurity security)
    {
        public SecurityDto ToDto() => new()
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
    }

    extension(DeviceDisk disk)
    {
        public DiskDto ToDto() => new()
        {
            Name = disk.Name,
            IsOsDisk = disk.IsOsDisk,
            Used = disk.Used,
            Size = disk.Size,
            HealthStatus = disk.HealthStatus
        };
    }

    extension(DeviceSoftware software)
    {
        public SoftwareDto ToDto() => new() { Name = software.Name };
    }

    extension(DiskCleanupRun run)
    {
        public DiskCleanupRunDto ToDto() => new(
            run.Id,
            run.DeviceId,
            run.StartedAt,
            run.CompletedAt,
            run.Status.ToDto(),
            run.Error,
            run.BytesFreed,
            run.FilesDeleted,
            run.FilesSkipped,
            run.Targets.Select(target => new DiskCleanupTargetDto(target.Target, target.BytesFreed, target.FilesDeleted, target.FilesSkipped, target.Errors)).ToList());
    }
}
