using Mycelium.Api.Messaging.SignalR.Connections;
using NUnit.Framework;

namespace Mycelium.Api.Messaging.SignalR.UnitTests;

public sealed class DeviceConnectionTrackerTests
{
    private DeviceConnectionTracker tracker = null!;

    [SetUp]
    public void SetUp() => tracker = new DeviceConnectionTracker();

    [Test]
    public void GetConnections_UnknownDevice_ReturnsEmpty()
    {
        Assert.That(tracker.GetConnections(1), Is.Empty);
    }

    [Test]
    public void Add_RegistersTheConnectionForThatDeviceOnly()
    {
        tracker.Add(1, "c1");
        tracker.Add(2, "c2");

        Assert.That(tracker.GetConnections(1), Is.EqualTo(new[] { "c1" }));
        Assert.That(tracker.GetConnections(2), Is.EqualTo(new[] { "c2" }));
    }

    [Test]
    public void Add_SameDeviceTwice_KeepsBothConnections()
    {
        tracker.Add(1, "c1");
        tracker.Add(1, "c2");

        Assert.That(tracker.GetConnections(1), Is.EquivalentTo(new[] { "c1", "c2" }));
    }

    [Test]
    public void Add_SameConnectionTwice_DoesNotDuplicate()
    {
        tracker.Add(1, "c1");
        tracker.Add(1, "c1");

        Assert.That(tracker.GetConnections(1), Is.EqualTo(new[] { "c1" }));
    }

    [Test]
    public void Add_ConnectionMovedToAnotherDevice_IsRemovedFromTheFirst()
    {
        tracker.Add(1, "c1");
        tracker.Add(2, "c1");

        Assert.That(tracker.GetConnections(1), Is.Empty);
        Assert.That(tracker.GetConnections(2), Is.EqualTo(new[] { "c1" }));
    }

    [Test]
    public void Remove_DropsOnlyThatConnection()
    {
        tracker.Add(1, "c1");
        tracker.Add(1, "c2");

        tracker.Remove("c1");

        Assert.That(tracker.GetConnections(1), Is.EqualTo(new[] { "c2" }));
    }

    [Test]
    public void Remove_UnknownConnection_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => tracker.Remove("missing"));
    }

    [Test]
    public void GetConnections_ReturnsASnapshot()
    {
        tracker.Add(1, "c1");
        var snapshot = tracker.GetConnections(1);

        tracker.Add(1, "c2");

        Assert.That(snapshot, Is.EqualTo(new[] { "c1" }));
    }

    [Test]
    public void ConcurrentAddAndRemove_LeavesATrackerWithoutConnections()
    {
        Parallel.For(0, 1000, i =>
        {
            tracker.Add(i % 10, $"c{i}");
            tracker.Remove($"c{i}");
        });

        for (var deviceId = 0; deviceId < 10; deviceId++)
        {
            Assert.That(tracker.GetConnections(deviceId), Is.Empty);
        }
    }
}
