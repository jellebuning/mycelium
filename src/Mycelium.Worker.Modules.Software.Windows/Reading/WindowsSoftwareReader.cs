using Microsoft.Win32;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Worker.Abstractions.Windows;
using Mycelium.Worker.Modules.Software.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Software.Windows.Reading;

#pragma warning disable CA1416
public sealed class WindowsSoftwareReader(IRegistryService registryService) : ISoftwareReader
{
    private static readonly (RegistryHive Hive, string SubKey)[] UninstallKeys =
    [
        (RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
        (RegistryHive.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"),
        (RegistryHive.CurrentUser, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall")
    ];

    public List<SoftwareDto> Read()
    {
        return UninstallKeys
            .SelectMany(x => ReadNames(x.Hive, x.SubKey))
            .Distinct()
            .Select(name => new SoftwareDto { Name = name })
            .ToList();
    }

    internal static bool ShouldInclude(string? name, bool isSystemComponent, bool isUpdate)
    {
        return !string.IsNullOrWhiteSpace(name) && !isSystemComponent && !isUpdate;
    }

    private IEnumerable<string> ReadNames(RegistryHive hive, string subKeyPath)
    {
        return registryService.GetUninstallEntries(hive, subKeyPath)
            .Where(entry => ShouldInclude(entry.DisplayName, entry.IsSystemComponent, entry.IsUpdate))
            .Select(entry => entry.DisplayName!);
    }
}
