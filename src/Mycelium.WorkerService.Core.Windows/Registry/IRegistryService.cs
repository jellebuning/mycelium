using Microsoft.Win32;

namespace Mycelium.WorkerService.Core.Windows.Registry;

public interface IRegistryService
{
    IReadOnlyList<RegistryUninstallEntry> GetUninstallEntries(RegistryHive hive, string subKeyPath);
}
