using Mycelium.Api.Features.Devices.v1.RestartDevice;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.RestartDevice;

public class RestartDeviceCommandHandlerTests
{
    [Test]
    public async Task Handle_SendsRestartRequestForDevice()
    {
        var devices = Substitute.For<IDeviceRepository>();
        devices.ExistsByIdAsync(3, Arg.Any<CancellationToken>()).Returns(true);
        var messenger = Substitute.For<IDeviceMessenger>();
        messenger.SendRestartRequestAsync(3, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new RestartDeviceCommandHandler(devices, messenger, TimeProvider.System);

        var result = await handler.Handle(new RestartDeviceCommand(3), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().DeviceId, Is.EqualTo(3));
        await messenger.Received(1).SendRestartRequestAsync(3, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_DeviceNotConnected_ReturnsConflict()
    {
        var devices = Substitute.For<IDeviceRepository>();
        devices.ExistsByIdAsync(3, Arg.Any<CancellationToken>()).Returns(true);
        var messenger = Substitute.For<IDeviceMessenger>();
        messenger.SendRestartRequestAsync(3, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new RestartDeviceCommandHandler(devices, messenger, TimeProvider.System);

        var result = await handler.Handle(new RestartDeviceCommand(3), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Conflict));
        Assert.That(result.Error!.Code, Is.EqualTo("Device.NotConnected"));
    }

    [Test]
    public async Task Handle_UnknownOrForeignDevice_ReturnsNotFoundAndSendsNothing()
    {
        var devices = Substitute.For<IDeviceRepository>();
        devices.ExistsByIdAsync(3, Arg.Any<CancellationToken>()).Returns(false);
        var messenger = Substitute.For<IDeviceMessenger>();
        var handler = new RestartDeviceCommandHandler(devices, messenger, TimeProvider.System);

        var result = await handler.Handle(new RestartDeviceCommand(3), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        await messenger.DidNotReceiveWithAnyArgs().SendRestartRequestAsync(default, default);
    }
}
