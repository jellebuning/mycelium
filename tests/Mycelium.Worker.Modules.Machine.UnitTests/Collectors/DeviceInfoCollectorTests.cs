using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Worker.Modules.Machine.Api;
using Mycelium.Worker.Modules.Machine.Abstractions.Reading;
using Mycelium.Worker.Modules.Machine.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Collectors;

public class DeviceInfoCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new DeviceInfoCollector(Substitute.For<IDeviceInfoReader>(), Substitute.For<IMachineApi>()).Key, Is.EqualTo("device-info"));
    }

    [Test]
    public async Task WithAReader_SendsTheReadDataOnTheEndpoint()
    {
        var data = new InformationDto();
        var reader = Substitute.For<IDeviceInfoReader>();
        reader.Read().Returns(data);
        var api = Substitute.For<IMachineApi>();
        var collector = new DeviceInfoCollector(reader, api);

        await collector.CollectAsync(CancellationToken.None);
        await api.Received(1).UpdateInformationAsync(data, Arg.Any<CancellationToken>());
    }
}
