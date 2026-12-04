using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Security.Abstractions.Scanning;
using Mycelium.Worker.Modules.Security.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Security.UnitTests.Jobs;

public class SecurityScanJobTests
{
    private static JobContext Context() => new(3, DateTime.UtcNow);

    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new SecurityScanJob(Substitute.For<ISecurityScanner>(), Substitute.For<IDeviceApiClient>(), TimeProvider.System).Key, Is.EqualTo("security-scan"));
    }

    [Test]
    public async Task Run_ScanCompleted_ReportsTheResult()
    {
        var scanner = Substitute.For<ISecurityScanner>();
        scanner.ScanAsync(Arg.Any<CancellationToken>()).Returns(true);
        var api = Substitute.For<IDeviceApiClient>();

        var error = await new SecurityScanJob(scanner, api, TimeProvider.System).ExecuteAsync(Context(), CancellationToken.None);

        Assert.That(error, Is.Null);
        await api.Received(1).PostAsync("security-scan/result", Arg.Any<JobRunReportDto<SecurityScanResultDto>>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Run_ScanDidNotComplete_ReturnsAnErrorAndReportsNoResult()
    {
        var scanner = Substitute.For<ISecurityScanner>();
        scanner.ScanAsync(Arg.Any<CancellationToken>()).Returns(false);
        var api = Substitute.For<IDeviceApiClient>();

        var error = await new SecurityScanJob(scanner, api, TimeProvider.System).ExecuteAsync(Context(), CancellationToken.None);

        Assert.That(error, Is.Not.Null);
        await api.DidNotReceiveWithAnyArgs().PostAsync<JobRunReportDto<SecurityScanResultDto>>(default!, default!, default);
    }
}
