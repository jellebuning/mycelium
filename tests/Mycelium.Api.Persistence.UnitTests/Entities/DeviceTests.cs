using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.UnitTests.Entities;

public class DeviceTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    [Test]
    public void Register_SetsNameTokenAndTimestamps()
    {
        var device = Device.Register("Laptop", "refresh", Now);

        Assert.That(device.Name, Is.EqualTo("Laptop"));
        Assert.That(device.RefreshToken, Is.EqualTo("refresh"));
        Assert.That(device.CreatedOn, Is.EqualTo(Now));
        Assert.That(device.LastActive, Is.EqualTo(Now));
    }

    [Test]
    public void IsOnline_WithinTheWindow_IsTrue()
    {
        var device = Device.Register("Laptop", "refresh", Now - Device.OnlineWindow + TimeSpan.FromSeconds(1));

        Assert.That(device.IsOnline(Now), Is.True);
    }

    [Test]
    public void IsOnline_ExactlyAtTheWindowEdge_IsTrue()
    {
        var device = Device.Register("Laptop", "refresh", Now - Device.OnlineWindow);

        Assert.That(device.IsOnline(Now), Is.True);
    }

    [Test]
    public void IsOnline_BeyondTheWindow_IsFalse()
    {
        var device = Device.Register("Laptop", "refresh", Now - Device.OnlineWindow - TimeSpan.FromSeconds(1));

        Assert.That(device.IsOnline(Now), Is.False);
    }

    [Test]
    public void RecordPing_MakesAnOfflineDeviceOnline()
    {
        var device = Device.Register("Laptop", "refresh", Now - TimeSpan.FromHours(1));

        device.RecordPing(Now);

        Assert.That(device.LastActive, Is.EqualTo(Now));
        Assert.That(device.IsOnline(Now), Is.True);
    }

    [Test]
    public void HasRefreshToken_MatchesOnlyTheCurrentToken()
    {
        var device = Device.Register("Laptop", "refresh", Now);

        Assert.That(device.HasRefreshToken("refresh"), Is.True);
        Assert.That(device.HasRefreshToken("other"), Is.False);
    }

    [Test]
    public void RotateRefreshToken_ReplacesTheToken()
    {
        var device = Device.Register("Laptop", "refresh", Now);

        device.RotateRefreshToken("new");

        Assert.That(device.HasRefreshToken("new"), Is.True);
        Assert.That(device.HasRefreshToken("refresh"), Is.False);
    }

    [Test]
    public void UpdateInformation_CopiesTheFieldsAndRenamesWhenANameIsGiven()
    {
        var device = Device.Register("Laptop", "refresh", Now);

        device.UpdateInformation("Renamed", new DeviceInformation { OsName = "Windows", Processor = "Ryzen", Manufacturer = "Dell" });

        Assert.That(device.Name, Is.EqualTo("Renamed"));
        Assert.That(device.DeviceInformation.OsName, Is.EqualTo("Windows"));
        Assert.That(device.DeviceInformation.Processor, Is.EqualTo("Ryzen"));
        Assert.That(device.DeviceInformation.Manufacturer, Is.EqualTo("Dell"));
    }

    [Test]
    public void UpdateInformation_WithoutAName_KeepsTheCurrentName()
    {
        var device = Device.Register("Laptop", "refresh", Now);

        device.UpdateInformation(null, new DeviceInformation { OsName = "Windows" });

        Assert.That(device.Name, Is.EqualTo("Laptop"));
    }

    [Test]
    public void UpdateSecurity_CopiesEveryField()
    {
        var device = Device.Register("Laptop", "refresh", Now);

        device.UpdateSecurity(new DeviceSecurity
        {
            LastScan = Now,
            Duration = TimeSpan.FromMinutes(3),
            AntivirusEnabled = true,
            TamperProtectionEnabled = true,
            PublicFirewallEnabled = true
        });

        Assert.That(device.DeviceSecurity.LastScan, Is.EqualTo(Now));
        Assert.That(device.DeviceSecurity.Duration, Is.EqualTo(TimeSpan.FromMinutes(3)));
        Assert.That(device.DeviceSecurity.AntivirusEnabled, Is.True);
        Assert.That(device.DeviceSecurity.TamperProtectionEnabled, Is.True);
        Assert.That(device.DeviceSecurity.PublicFirewallEnabled, Is.True);
        Assert.That(device.DeviceSecurity.NisEnabled, Is.False);
    }

    [Test]
    public void ReportDisks_AddsNewUpdatesKnownAndRemovesDisksThatAreNoLongerReported()
    {
        var device = Device.Register("Laptop", "refresh", Now);
        device.Disks.Add(new DeviceDisk { Name = "C:", Size = 100, Used = 10 });
        device.Disks.Add(new DeviceDisk { Name = "D:", Size = 200, Used = 20 });

        device.ReportDisks(
        [
            new DeviceDisk { Name = "C:", Size = 100, Used = 55, HealthStatus = "OK" },
            new DeviceDisk { Name = "E:", Size = 300, Used = 30 }
        ]);

        Assert.That(device.Disks.Select(disk => disk.Name), Is.EquivalentTo(new[] { "C:", "E:" }));
        var c = device.Disks.Single(disk => disk.Name == "C:");
        Assert.That(c.Used, Is.EqualTo(55));
        Assert.That(c.HealthStatus, Is.EqualTo("OK"));
    }

    [Test]
    public void ReportDisks_WithAnEmptyReport_RemovesAllDisks()
    {
        var device = Device.Register("Laptop", "refresh", Now);
        device.Disks.Add(new DeviceDisk { Name = "C:" });

        device.ReportDisks([]);

        Assert.That(device.Disks, Is.Empty);
    }

    [Test]
    public void ReportSoftware_AddsOnlyMissingEntries()
    {
        var device = Device.Register("Laptop", "refresh", Now);
        device.Software.Add(new DeviceSoftware { Name = "7-Zip" });

        device.ReportSoftware(["7-Zip", "Git"]);
        device.ReportSoftware(["Git"]);

        Assert.That(device.Software.Select(software => software.Name), Is.EquivalentTo(new[] { "7-Zip", "Git" }));
    }
}
