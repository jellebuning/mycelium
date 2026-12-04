using System.Runtime.InteropServices;

namespace Mycelium.Worker.Modules.DeviceInfo.Windows.Hardware;

internal static class Kernel32Helper
{
    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetPhysicallyInstalledSystemMemory(out long totalMemoryInKilobytes);
}
