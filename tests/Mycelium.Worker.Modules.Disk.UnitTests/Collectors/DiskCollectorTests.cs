using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Modules.Disk.Abstractions.Reading;
using Mycelium.Worker.Modules.Disk.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.Disk.UnitTests.Collectors;

public class DiskCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new DiskCollector().Key, Is.EqualTo("disk"));
    }

    [Test]
    public void WithoutAReader_IsUnsupported()
    {
        Assert.That(new DiskCollector().IsSupported, Is.False);
    }

    [Test]
    public async Task WithoutAReader_Collecting_Throws()
    {
        var api = Substitute.For<IDeviceApiClient>();

        await Assert.ThatAsync(() => new DiskCollector().CollectAsync(api, CancellationToken.None), Throws.InvalidOperationException);
    }

    [Test]
    public async Task WithAReader_PutsTheDisksOnTheDisksEndpoint()
    {
        var disks = new List<DiskDto> { new() { Name = "C:" } };
        var reader = Substitute.For<IDiskReader>();
        reader.Read().Returns(disks);
        var api = Substitute.For<IDeviceApiClient>();
        var collector = new DiskCollector(reader);

        await collector.CollectAsync(api, CancellationToken.None);

        Assert.That(collector.IsSupported, Is.True);
        await api.Received(1).PutAsync("disks", disks, Arg.Any<CancellationToken>());
    }
}
