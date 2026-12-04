using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;
using Mycelium.Worker.Modules.Disks.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.Disks.UnitTests.Collectors;

public class DiskCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new DiskCollector(Substitute.For<IDiskReader>(), Substitute.For<IDeviceApiClient>()).Key, Is.EqualTo("disk"));
    }

    [Test]
    public async Task WithAReader_PutsTheDisksOnTheDisksEndpoint()
    {
        var disks = new List<DiskDto> { new() { Name = "C:" } };
        var reader = Substitute.For<IDiskReader>();
        reader.Read().Returns(disks);
        var api = Substitute.For<IDeviceApiClient>();
        var collector = new DiskCollector(reader, api);

        await collector.CollectAsync(CancellationToken.None);
        await api.Received(1).PutAsync("disks", disks, Arg.Any<CancellationToken>());
    }
}
