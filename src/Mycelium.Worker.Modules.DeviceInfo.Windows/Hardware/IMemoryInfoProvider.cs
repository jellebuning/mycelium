namespace Mycelium.Worker.Modules.DeviceInfo.Windows.Hardware;

public interface IMemoryInfoProvider
{
    long GetInstalledMemoryKilobytes();
}
