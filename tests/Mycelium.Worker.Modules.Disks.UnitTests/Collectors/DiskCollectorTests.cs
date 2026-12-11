using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Worker.Modules.Disks.Api;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;
using Mycelium.Worker.Modules.Disks.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.Disks.UnitTests.Collectors;

public class DiskCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new DiskCollector(Substitute.For<IDiskReader>(), Substitute.For<IDisksApi>()).Key, Is.EqualTo("disk"));
    }

    [Test]
    public async Task WithAReader_SendsTheDisksOnTheDisksEndpoint()
    {
        var disks = new List<DiskDto> { new() { Name = "C:" } };
        var reader = Substitute.For<IDiskReader>();
        reader.ReadAsync(Arg.Any<CancellationToken>()).Returns(disks);
        var api = Substitute.For<IDisksApi>();
        var collector = new DiskCollector(reader, api);

        await collector.CollectAsync(CancellationToken.None);
        await api.Received(1).UpdateDisksAsync(disks, Arg.Any<CancellationToken>());
    }
}
