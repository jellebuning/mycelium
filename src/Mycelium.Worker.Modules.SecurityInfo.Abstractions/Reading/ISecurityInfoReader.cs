using Mycelium.Contracts.Dto.Device.Security;

namespace Mycelium.Worker.Modules.Security.Abstractions.Reading;

/// <summary>Reads the security status of the current OS. One implementation per supported platform.</summary>
public interface ISecurityInfoReader
{
    SecurityDto Read();
}
