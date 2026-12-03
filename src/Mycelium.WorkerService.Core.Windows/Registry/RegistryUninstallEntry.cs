namespace Mycelium.WorkerService.Core.Windows.Registry;

public sealed record RegistryUninstallEntry(string? DisplayName, bool IsSystemComponent, bool IsUpdate);
