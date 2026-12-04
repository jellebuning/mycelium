using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Modules.DeviceInfo.Abstractions.Reading;
using Mycelium.Worker.Modules.DeviceInfo.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.DeviceInfo.UnitTests.Collectors;

public class DeviceInfoCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new DeviceInfoCollector().Key, Is.EqualTo("device-info"));
    }

    [Test]
    public void WithoutAReader_IsUnsupported()
    {
        Assert.That(new DeviceInfoCollector().IsSupported, Is.False);
    }

    [Test]
    public async Task WithoutAReader_Collecting_Throws()
    {
        var api = Substitute.For<IDeviceApiClient>();

        await Assert.ThatAsync(() => new DeviceInfoCollector().CollectAsync(api, CancellationToken.None), Throws.InvalidOperationException);
    }

    [Test]
    public async Task WithAReader_PutsTheReadDataOnTheEndpoint()
    {
        var data = new InformationDto();
        var reader = Substitute.For<IDeviceInfoReader>();
        reader.Read().Returns(data);
        var api = Substitute.For<IDeviceApiClient>();
        var collector = new DeviceInfoCollector(reader);

        await collector.CollectAsync(api, CancellationToken.None);

        Assert.That(collector.IsSupported, Is.True);
        await api.Received(1).PutAsync("", data, Arg.Any<CancellationToken>());
    }
}
