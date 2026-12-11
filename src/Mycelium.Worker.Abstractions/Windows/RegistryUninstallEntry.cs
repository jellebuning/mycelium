namespace Mycelium.Worker.Abstractions.Windows;

public sealed record RegistryUninstallEntry(string? DisplayName, bool IsSystemComponent, bool IsUpdate);
