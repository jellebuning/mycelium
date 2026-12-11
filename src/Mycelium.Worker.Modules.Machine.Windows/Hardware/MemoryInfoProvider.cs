namespace Mycelium.Worker.Modules.Machine.Windows.Hardware;

public sealed class MemoryInfoProvider : IMemoryInfoProvider
{
    public long GetInstalledMemoryKilobytes()
    {
        Kernel32Helper.GetPhysicallyInstalledSystemMemory(out var kilobytes);
        return kilobytes;
    }
}
