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
        Assert.That(new SoftwareCollector().Key, Is.EqualTo("software"));
    }

    [Test]
    public void WithoutAReader_IsUnsupported()
    {
        Assert.That(new SoftwareCollector().IsSupported, Is.False);
    }

    [Test]
    public async Task WithoutAReader_Collecting_Throws()
    {
        var api = Substitute.For<IDeviceApiClient>();

        await Assert.ThatAsync(() => new SoftwareCollector().CollectAsync(api, CancellationToken.None), Throws.InvalidOperationException);
    }

    [Test]
    public async Task WithAReader_PutsTheReadDataOnTheEndpoint()
    {
        var data = new List<SoftwareDto>();
        var reader = Substitute.For<ISoftwareReader>();
        reader.Read().Returns(data);
        var api = Substitute.For<IDeviceApiClient>();
        var collector = new SoftwareCollector(reader);

        await collector.CollectAsync(api, CancellationToken.None);

        Assert.That(collector.IsSupported, Is.True);
        await api.Received(1).PutAsync("software", data, Arg.Any<CancellationToken>());
    }
}
