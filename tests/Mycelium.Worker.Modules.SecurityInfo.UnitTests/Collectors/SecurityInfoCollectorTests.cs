using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Modules.SecurityInfo.Abstractions.Reading;
using Mycelium.Worker.Modules.SecurityInfo.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.SecurityInfo.UnitTests.Collectors;

public class SecurityInfoCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new SecurityInfoCollector().Key, Is.EqualTo("security-info"));
    }

    [Test]
    public void WithoutAReader_IsUnsupported()
    {
        Assert.That(new SecurityInfoCollector().IsSupported, Is.False);
    }

    [Test]
    public async Task WithoutAReader_Collecting_Throws()
    {
        var api = Substitute.For<IDeviceApiClient>();

        await Assert.ThatAsync(() => new SecurityInfoCollector().CollectAsync(api, CancellationToken.None), Throws.InvalidOperationException);
    }

    [Test]
    public async Task WithAReader_PutsTheReadDataOnTheEndpoint()
    {
        var data = new SecurityDto { LastSecurityScanDto = new LastSecurityScanDto() };
        var reader = Substitute.For<ISecurityInfoReader>();
        reader.Read().Returns(data);
        var api = Substitute.For<IDeviceApiClient>();
        var collector = new SecurityInfoCollector(reader);

        await collector.CollectAsync(api, CancellationToken.None);

        Assert.That(collector.IsSupported, Is.True);
        await api.Received(1).PutAsync("security", data, Arg.Any<CancellationToken>());
    }
}
