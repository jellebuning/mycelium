using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Modules.Security.Abstractions.Scanning;
using Mycelium.Worker.Modules.Security.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Security.UnitTests.Jobs;

public class SecurityScanJobTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new SecurityScanJob(Substitute.For<ISecurityScanner>()).Key, Is.EqualTo("security-scan"));
    }

    [Test]
    public async Task Run_ScanCompleted_ReturnsTheResult()
    {
        var scanner = Substitute.For<ISecurityScanner>();
        scanner.ScanAsync(Arg.Any<CancellationToken>()).Returns(true);

        var result = await new SecurityScanJob(scanner).RunAsync(CancellationToken.None);

        Assert.That(result, Is.InstanceOf<SecurityScanResultDto>());
    }

    [Test]
    public void Run_ScanDidNotComplete_Throws()
    {
        var scanner = Substitute.For<ISecurityScanner>();
        scanner.ScanAsync(Arg.Any<CancellationToken>()).Returns(false);

        Assert.That(() => new SecurityScanJob(scanner).RunAsync(CancellationToken.None), Throws.InvalidOperationException);
    }
}
