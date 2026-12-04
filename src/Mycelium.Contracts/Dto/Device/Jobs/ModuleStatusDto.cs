namespace Mycelium.Contracts.Dto.Device.Jobs;

public sealed record ModuleStatusDto(
    string Key,
    bool Supported,
    DateTime? LastSuccessAt,
    DateTime? LastErrorAt,
    string? LastError);
