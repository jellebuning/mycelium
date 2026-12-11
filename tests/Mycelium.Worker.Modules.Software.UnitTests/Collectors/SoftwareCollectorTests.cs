using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Worker.Modules.Software.Api;
using Mycelium.Worker.Modules.Software.Abstractions.Reading;
using Mycelium.Worker.Modules.Software.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.Software.UnitTests.Collectors;

public class SoftwareCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new SoftwareCollector(Substitute.For<ISoftwareReader>(), Substitute.For<ISoftwareApi>()).Key, Is.EqualTo("software"));
    }

    [Test]
    public async Task WithAReader_SendsTheReadDataOnTheEndpoint()
    {
        var data = new List<SoftwareDto>();
        var reader = Substitute.For<ISoftwareReader>();
        reader.Read().Returns(data);
        var api = Substitute.For<ISoftwareApi>();
        var collector = new SoftwareCollector(reader, api);

        await collector.CollectAsync(CancellationToken.None);
        await api.Received(1).UpdateSoftwareAsync(data, Arg.Any<CancellationToken>());
    }
}
