using System.ServiceProcess;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Access.AnyDesk.Services;
using NSubstitute;

namespace Mycelium.Worker.Modules.Access.UnitTests.AnyDesk;

#pragma warning disable CA1416
public class AnyDeskServiceTests
{
    [Test]
    public async Task Start_ServiceAlreadyRunning_DoesNotCallStart()
    {
        var processRunner = Substitute.For<IProcessRunner>();
        var processHandle = Substitute.For<IProcessHandle>();
        processHandle.ReadLineAsync(Arg.Any<CancellationToken>()).Returns("connection-id-1");
        processRunner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(processHandle);

        var serviceController = Substitute.For<IServiceControllerWrapper>();
        serviceController.Status.Returns(ServiceControllerStatus.Running);

        var service = new AnyDeskService(processRunner, serviceController);

        var result = await service.StartAsync(CancellationToken.None);

        serviceController.DidNotReceive().Start();
        await serviceController.Received(1).WaitForStatusAsync(ServiceControllerStatus.Running, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
        Assert.That(result.Id, Is.EqualTo("connection-id-1"));
    }

    [Test]
    public async Task Start_ServiceStopped_CallsStartBeforeWaiting()
    {
        var processRunner = Substitute.For<IProcessRunner>();
        var processHandle = Substitute.For<IProcessHandle>();
        processHandle.ReadLineAsync(Arg.Any<CancellationToken>()).Returns("connection-id-2");
        processRunner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(processHandle);

        var serviceController = Substitute.For<IServiceControllerWrapper>();
        serviceController.Status.Returns(ServiceControllerStatus.Stopped);

        var service = new AnyDeskService(processRunner, serviceController);

        var result = await service.StartAsync(CancellationToken.None);

        serviceController.Received(1).Start();
        await serviceController.Received(1).WaitForStatusAsync(ServiceControllerStatus.Running, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
        Assert.That(result.Id, Is.EqualTo("connection-id-2"));
    }

    [Test]
    public async Task Start_NoIdReturned_Throws()
    {
        var processRunner = Substitute.For<IProcessRunner>();
        var processHandle = Substitute.For<IProcessHandle>();
        processHandle.ReadLineAsync(Arg.Any<CancellationToken>()).Returns((string?)null);
        processRunner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(processHandle);

        var serviceController = Substitute.For<IServiceControllerWrapper>();
        serviceController.Status.Returns(ServiceControllerStatus.Running);

        var service = new AnyDeskService(processRunner, serviceController);

        var ex = (await Assert.ThrowsAsync<InvalidOperationException>(() => service.StartAsync(CancellationToken.None)))!;
        Assert.That(ex.Message, Is.EqualTo("AnyDesk id not found"));
    }

    [Test]
    public async Task Stop_ServiceAlreadyStopped_DoesNothing()
    {
        var processRunner = Substitute.For<IProcessRunner>();
        var serviceController = Substitute.For<IServiceControllerWrapper>();
        serviceController.Status.Returns(ServiceControllerStatus.Stopped);

        var service = new AnyDeskService(processRunner, serviceController);

        await service.StopAsync(CancellationToken.None);

        serviceController.DidNotReceive().Stop();
        await serviceController.DidNotReceive().WaitForStatusAsync(Arg.Any<ServiceControllerStatus>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Stop_ServiceRunning_StopsAndWaits()
    {
        var processRunner = Substitute.For<IProcessRunner>();
        var serviceController = Substitute.For<IServiceControllerWrapper>();
        serviceController.Status.Returns(ServiceControllerStatus.Running);

        var service = new AnyDeskService(processRunner, serviceController);

        await service.StopAsync(CancellationToken.None);

        serviceController.Received(1).Stop();
        await serviceController.Received(1).WaitForStatusAsync(ServiceControllerStatus.Stopped, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
    }

    [TestCase(ServiceControllerStatus.Running, true)]
    [TestCase(ServiceControllerStatus.Stopped, false)]
    public void IsRunning_ReflectsControllerStatus(ServiceControllerStatus status, bool expected)
    {
        var processRunner = Substitute.For<IProcessRunner>();
        var serviceController = Substitute.For<IServiceControllerWrapper>();
        serviceController.Status.Returns(status);

        var service = new AnyDeskService(processRunner, serviceController);

        Assert.That(service.IsRunning, Is.EqualTo(expected));
    }
}
