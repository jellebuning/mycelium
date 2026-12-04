using Microsoft.Win32;

namespace Mycelium.Worker.Abstractions.Windows;

/// <summary>Windows registry access. Implemented by the Windows platform project.</summary>
public interface IRegistryService
{
    IReadOnlyList<RegistryUninstallEntry> GetUninstallEntries(RegistryHive hive, string subKeyPath);
}
