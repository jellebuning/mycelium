using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Modules.Security.Abstractions.Reading;
using Mycelium.Worker.Modules.Security.Collectors;
using NSubstitute;

namespace Mycelium.Worker.Modules.Security.UnitTests.Collectors;

public class SecurityInfoCollectorTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new SecurityInfoCollector(Substitute.For<ISecurityInfoReader>(), Substitute.For<IDeviceApiClient>()).Key, Is.EqualTo("security-info"));
    }

    [Test]
    public async Task WithAReader_PutsTheReadDataOnTheEndpoint()
    {
        var data = new SecurityDto { LastSecurityScanDto = new LastSecurityScanDto() };
        var reader = Substitute.For<ISecurityInfoReader>();
        reader.Read().Returns(data);
        var api = Substitute.For<IDeviceApiClient>();
        var collector = new SecurityInfoCollector(reader, api);

        await collector.CollectAsync(CancellationToken.None);
        await api.Received(1).PutAsync("security", data, Arg.Any<CancellationToken>());
    }
}
