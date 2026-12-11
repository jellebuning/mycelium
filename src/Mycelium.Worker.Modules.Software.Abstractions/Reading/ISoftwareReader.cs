using Mycelium.Contracts.Dto.Device.Software;

namespace Mycelium.Worker.Modules.Software.Abstractions.Reading;

/// <summary>Reads the installed software of the current OS. One implementation per supported platform.</summary>
public interface ISoftwareReader
{
    List<SoftwareDto> Read();
}
