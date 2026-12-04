using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Modules.Software.Abstractions.Reading;
using Mycelium.Worker.Modules.Software.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.Software.UnitTests.Collectors;

public class SoftwareCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new SoftwareCollector(Substitute.For<ISoftwareReader>(), Substitute.For<IDeviceApiClient>()).Key, Is.EqualTo("software"));
    }

    [Test]
    public async Task WithAReader_PutsTheReadDataOnTheEndpoint()
    {
        var data = new List<SoftwareDto>();
        var reader = Substitute.For<ISoftwareReader>();
        reader.Read().Returns(data);
        var api = Substitute.For<IDeviceApiClient>();
        var collector = new SoftwareCollector(reader, api);

        await collector.CollectAsync(CancellationToken.None);
        await api.Received(1).PutAsync("software", data, Arg.Any<CancellationToken>());
    }
}
