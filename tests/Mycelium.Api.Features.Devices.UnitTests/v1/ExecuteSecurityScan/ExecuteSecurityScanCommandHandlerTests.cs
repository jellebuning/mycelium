using Mycelium.Api.Features.Devices.v1.ExecuteSecurityScan;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.ExecuteSecurityScan;

public class ExecuteSecurityScanCommandHandlerTests
{
    [Test]
    public async Task Handle_SendsSecurityScanRequestForDevice()
    {
        var devices = Substitute.For<IDeviceRepository>();
        devices.ExistsByIdAsync(5, Arg.Any<CancellationToken>()).Returns(true);
        var messenger = Substitute.For<IDeviceMessenger>();
        messenger.SendSecurityScanRequestAsync(5, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new ExecuteSecurityScanCommandHandler(devices, messenger, TimeProvider.System);

        var result = await handler.Handle(new ExecuteSecurityScanCommand(5), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().DeviceId, Is.EqualTo(5));
        await messenger.Received(1).SendSecurityScanRequestAsync(5, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_DeviceNotConnected_ReturnsConflict()
    {
        var devices = Substitute.For<IDeviceRepository>();
        devices.ExistsByIdAsync(5, Arg.Any<CancellationToken>()).Returns(true);
        var messenger = Substitute.For<IDeviceMessenger>();
        messenger.SendSecurityScanRequestAsync(5, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new ExecuteSecurityScanCommandHandler(devices, messenger, TimeProvider.System);

        var result = await handler.Handle(new ExecuteSecurityScanCommand(5), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Conflict));
        Assert.That(result.Error!.Code, Is.EqualTo("Device.NotConnected"));
    }

    [Test]
    public async Task Handle_UnknownOrForeignDevice_ReturnsNotFoundAndSendsNothing()
    {
        var devices = Substitute.For<IDeviceRepository>();
        devices.ExistsByIdAsync(5, Arg.Any<CancellationToken>()).Returns(false);
        var messenger = Substitute.For<IDeviceMessenger>();
        var handler = new ExecuteSecurityScanCommandHandler(devices, messenger, TimeProvider.System);

        var result = await handler.Handle(new ExecuteSecurityScanCommand(5), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        await messenger.DidNotReceiveWithAnyArgs().SendSecurityScanRequestAsync(default, default);
    }
}
