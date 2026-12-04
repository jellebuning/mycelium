namespace Mycelium.Worker.Modules.Machine.Windows.Hardware;

public interface IMemoryInfoProvider
{
    long GetInstalledMemoryKilobytes();
}
