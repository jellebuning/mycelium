using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Worker.Abstractions.Windows;
using Mycelium.Worker.Modules.DeviceInfo.Abstractions.Reading;
using Mycelium.Worker.Modules.DeviceInfo.Windows.Hardware;

namespace Mycelium.Worker.Modules.DeviceInfo.Windows.Reading;

#pragma warning disable CA1416
public sealed class WindowsDeviceInfoReader(IWmiQueryService wmiQueryService, IMemoryInfoProvider memoryInfoProvider) : IDeviceInfoReader
{
    public InformationDto Read()
    {
        var memKb = memoryInfoProvider.GetInstalledMemoryKilobytes();
        return new InformationDto
        {
            DeviceName = Environment.MachineName,
            OsName = GetSystemManagementString("Win32_OperatingSystem", "Caption"),
            OsVersion = Environment.OSVersion.VersionString,
            Version = Environment.Version.ToString(),

            Manufacturer = GetSystemManagementString("Win32_ComputerSystem", "Manufacturer"),
            ProductName = GetSystemManagementString("Win32_ComputerSystemProduct", "Name"),
            InstalledRam = (memKb / 1024 / 1024).ToString(),
            Processor = GetSystemManagementString("Win32_Processor", "Name"),
            GraphicsCard = GetSystemManagementString("Win32_VideoController", "Caption")
        };
    }

    private string GetSystemManagementString(string key, string resultKey, string scope = "")
    {
        var rows = wmiQueryService.Query("SELECT * FROM " + key, scope);
        var res = new List<object?>();
        foreach (var row in rows)
        {
            try
            {
                res.Add(row[resultKey]);
            }
            catch
            {
                // ignored
            }
        }

        return string.Join(", ", res);
    }
}
