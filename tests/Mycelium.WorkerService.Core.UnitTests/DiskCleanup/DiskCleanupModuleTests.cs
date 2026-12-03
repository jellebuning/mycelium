using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.WorkerService.Common.Api;
using Mycelium.WorkerService.Core.DeviceInformation.Interfaces;
using Mycelium.WorkerService.Core.DiskCleanup;
using Mycelium.WorkerService.Core.DiskCleanup.Models;
using Mycelium.WorkerService.Core.UnitTests.TestSupport;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.WorkerService.Core.UnitTests.DiskCleanup;

public class DiskCleanupModuleTests
{
    private static readonly DiskCleanupMessage Message = new(TimeSpan.FromHours(24), TimeSpan.FromDays(7));

    private IDiskCleaner cleaner = null!;
    private IDiskInformationRetriever retriever = null!;

    [SetUp]
    public void SetUp()
    {
        cleaner = Substitute.For<IDiskCleaner>();
        retriever = Substitute.For<IDiskInformationRetriever>();
        retriever.Retrieve().Returns([new DiskDto { Name = "C:" }]);
    }

    [Test]
    public async Task OnMessageReceived_CleansReportsResultAndRefreshesDisks()
    {
        var target = new DiskCleanupTargetDto("/tmp", 100, 2, 1, ["warning"]);
        cleaner.Clean(Message, Arg.Any<CancellationToken>())
            .Returns(new DiskCleanupReport([target]));
        var module = CreateModule(out var handler, _ => HttpStatusCode.OK);

        var result = await Invoke(module);

        Assert.That(result!.Targets, Is.EqualTo(new[] { target }));
        Assert.That(handler.Requests.Select(r => $"{r.Method} {r.RequestUri!.AbsolutePath}"), Is.EqualTo(new[]
        {
            "POST /api/v1/devices/1/disk-cleanup/result",
            "PUT /api/v1/devices/1/disks"
        }));
    }

    [Test]
    public async Task OnMessageReceived_CleanerThrows_ReportsTheErrorInsteadOfThrowing()
    {
        cleaner.Clean(Message, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DiskCleanupReport>(new InvalidOperationException("boom")));
        var module = CreateModule(out var handler, _ => HttpStatusCode.OK);

        var result = await Invoke(module);

        Assert.That(result!.Targets.Select(t => t.Target), Is.EqualTo(new[] { "cleanup" }));
        Assert.That(result.Targets.SelectMany(t => t.Errors), Is.EqualTo(new[] { "boom" }));
        Assert.That(handler.Requests, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task OnMessageReceived_ReportingFails_StillRefreshesDisksAndDoesNotThrow()
    {
        cleaner.Clean(Message, Arg.Any<CancellationToken>()).Returns(new DiskCleanupReport([]));
        var module = CreateModule(out var handler, request =>
            request.Method == HttpMethod.Post ? HttpStatusCode.InternalServerError : HttpStatusCode.OK);

        var result = await Invoke(module);

        Assert.That(result, Is.Not.Null);
        Assert.That(handler.Requests.Any(r => r.Method == HttpMethod.Put), Is.True);
    }

    [Test]
    public async Task OnMessageReceived_WhileAlreadyRunning_IgnoresTheSecondRequest()
    {
        var gate = new TaskCompletionSource<DiskCleanupReport>();
        cleaner.Clean(Message, Arg.Any<CancellationToken>()).Returns(gate.Task);
        var module = CreateModule(out _, _ => HttpStatusCode.OK);

        var first = Invoke(module);
        var second = await Invoke(module);
        gate.SetResult(new DiskCleanupReport([]));
        await first;

        Assert.That(second, Is.Null);
        await cleaner.Received(1).Clean(Message, Arg.Any<CancellationToken>());
    }

    private DiskCleanupModule CreateModule(out FakeHttpMessageHandler handler, Func<HttpRequestMessage, HttpStatusCode> status)
    {
        handler = new FakeHttpMessageHandler(request => Task.FromResult(new HttpResponseMessage(status(request))));
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost") };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Id"] = "1" })
            .Build();
        var api = new MyceliumApiService(client, configuration, NullLogger<MyceliumApiService>.Instance);

        return new DiskCleanupModule(
            ConsumerConfigFactory.Create<DiskCleanupMessage>(),
            NullLogger<DiskCleanupMessage>.Instance,
            NullLogger<DiskCleanupModule>.Instance,
            cleaner,
            retriever,
            api);
    }

    private static Task<DiskCleanupResultDto?> Invoke(DiskCleanupModule module) =>
        (Task<DiskCleanupResultDto?>)ConsumerConfigFactory.InvokeOnMessageReceived(module, Message);
}
