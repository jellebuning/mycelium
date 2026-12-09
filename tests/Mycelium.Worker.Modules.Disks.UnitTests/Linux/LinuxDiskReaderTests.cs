using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Disks.Linux.Reading;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Worker.Modules.Disks.UnitTests.Linux;

public class LinuxDiskReaderTests
{
    private static (LinuxDiskReader Retriever, IProcessRunner ProcessRunner) CreateRetriever()
    {
        var processRunner = Substitute.For<IProcessRunner>();
        return (new LinuxDiskReader(processRunner), processRunner);
    }

    private static IProcessHandle CreateHandle(string output)
    {
        var handle = Substitute.For<IProcessHandle>();
        handle.ReadToEndAsync(Arg.Any<CancellationToken>()).Returns(output);
        return handle;
    }

    [Test]
    public async Task GetParentDisk_LsblkReturnsParentName_ReturnsDevPrefixedName()
    {
        var (retriever, processRunner) = CreateRetriever();
        var lsblkHandle = CreateHandle("sda\n");
        processRunner.Start("lsblk", "-no pkname /dev/sda1").Returns(lsblkHandle);

        var result = await retriever.GetParentDiskAsync("/dev/sda1", CancellationToken.None);

        Assert.That(result, Is.EqualTo("/dev/sda"));
    }

    [Test]
    public async Task GetParentDisk_LsblkReturnsEmpty_ReturnsOriginalDevice()
    {
        var (retriever, processRunner) = CreateRetriever();
        var lsblkHandle = CreateHandle(string.Empty);
        processRunner.Start("lsblk", "-no pkname /dev/sda").Returns(lsblkHandle);

        var result = await retriever.GetParentDiskAsync("/dev/sda", CancellationToken.None);

        Assert.That(result, Is.EqualTo("/dev/sda"));
    }

    [Test]
    public async Task GetHealthForDevice_SmartctlReportsPassed_ReturnsOk()
    {
        var (retriever, processRunner) = CreateRetriever();
        var lsblkHandle = CreateHandle("sda\n");
        var smartctlHandle = CreateHandle("""{"smart_status":{"passed":true}}""");
        processRunner.Start("lsblk", "-no pkname /dev/sda1").Returns(lsblkHandle);
        processRunner.Start("smartctl", "-a -j /dev/sda").Returns(smartctlHandle);

        var result = await retriever.GetHealthForDeviceAsync("/dev/sda1", CancellationToken.None);

        Assert.That(result, Is.EqualTo("OK"));
    }

    [Test]
    public async Task GetHealthForDevice_SmartctlReportsFailing_ReturnsFailing()
    {
        var (retriever, processRunner) = CreateRetriever();
        var lsblkHandle = CreateHandle("sda\n");
        var smartctlHandle = CreateHandle("""{"smart_status":{"passed":false}}""");
        processRunner.Start("lsblk", "-no pkname /dev/sda1").Returns(lsblkHandle);
        processRunner.Start("smartctl", "-a -j /dev/sda").Returns(smartctlHandle);

        var result = await retriever.GetHealthForDeviceAsync("/dev/sda1", CancellationToken.None);

        Assert.That(result, Is.EqualTo("Failing"));
    }

    [Test]
    public async Task GetHealthForDevice_SmartctlReturnsNoOutput_ReturnsNull()
    {
        var (retriever, processRunner) = CreateRetriever();
        var lsblkHandle = CreateHandle("sda\n");
        var smartctlHandle = CreateHandle(string.Empty);
        processRunner.Start("lsblk", "-no pkname /dev/sda1").Returns(lsblkHandle);
        processRunner.Start("smartctl", "-a -j /dev/sda").Returns(smartctlHandle);

        var result = await retriever.GetHealthForDeviceAsync("/dev/sda1", CancellationToken.None);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void ParseSmartctlHealth_PassedTrue_ReturnsOk()
    {
        const string json = """{"smart_status":{"passed":true}}""";

        var result = LinuxDiskReader.ParseSmartctlHealth(json);

        Assert.That(result, Is.EqualTo("OK"));
    }

    [Test]
    public void ParseSmartctlHealth_PassedFalse_ReturnsFailing()
    {
        const string json = """{"smart_status":{"passed":false}}""";

        var result = LinuxDiskReader.ParseSmartctlHealth(json);

        Assert.That(result, Is.EqualTo("Failing"));
    }

    [Test]
    public void ParseSmartctlHealth_MissingSmartStatusProperty_ReturnsNull()
    {
        const string json = """{"other_property":123}""";

        var result = LinuxDiskReader.ParseSmartctlHealth(json);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void ParseSmartctlHealth_EmptyString_ReturnsNull()
    {
        var result = LinuxDiskReader.ParseSmartctlHealth(string.Empty);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void ParseSmartctlHealth_WhitespaceString_ReturnsNull()
    {
        var result = LinuxDiskReader.ParseSmartctlHealth("   ");

        Assert.That(result, Is.Null);
    }

    [Test]
    public void ParseSmartctlHealth_MalformedJson_Throws()
    {
        Assert.That(() => LinuxDiskReader.ParseSmartctlHealth("not-json"),
            Throws.InstanceOf<System.Text.Json.JsonException>());
    }

    [Test]
    public void FindDeviceForMountPoint_MatchFound_ReturnsDevice()
    {
        var lines = new[]
        {
            "/dev/sda1 / ext4 rw,relatime 0 0",
            "/dev/sda2 /boot ext4 rw,relatime 0 0"
        };

        var result = LinuxDiskReader.FindDeviceForMountPoint(lines, "/boot");

        Assert.That(result, Is.EqualTo("/dev/sda2"));
    }

    [Test]
    public void FindDeviceForMountPoint_NoMatch_ReturnsNull()
    {
        var lines = new[] { "/dev/sda1 / ext4 rw,relatime 0 0" };

        var result = LinuxDiskReader.FindDeviceForMountPoint(lines, "/data");

        Assert.That(result, Is.Null);
    }

    [Test]
    public void FindDeviceForMountPoint_LineWithFewerThanTwoFields_IsSkipped()
    {
        var lines = new[] { "malformed-line", "/dev/sda1 / ext4 rw,relatime 0 0" };

        var result = LinuxDiskReader.FindDeviceForMountPoint(lines, "/");

        Assert.That(result, Is.EqualTo("/dev/sda1"));
    }

    [TestCase("/dev/sda1", true)]
    [TestCase("/dev/nvme0n1p2", true)]
    [TestCase("/dev/mapper/vg-root", true)]
    [TestCase("/dev/loop3", false)]
    [TestCase("proc", false)]
    [TestCase("tmpfs", false)]
    [TestCase("cgroup2", false)]
    [TestCase(null, false)]
    public void IsBlockDevice_OnlyAcceptsRealBlockDevices(string? device, bool expected)
    {
        Assert.That(LinuxDiskReader.IsBlockDevice(device), Is.EqualTo(expected));
    }

    [Test]
    public void FindDeviceForMountPoint_MountPointWithEscapedSpace_ReturnsDevice()
    {
        var lines = new[] { @"/dev/sdb1 /mnt/my\040disk ext4 rw,relatime 0 0" };

        var result = LinuxDiskReader.FindDeviceForMountPoint(lines, "/mnt/my disk");

        Assert.That(result, Is.EqualTo("/dev/sdb1"));
    }

    [Test]
    public async Task GetHealthForDevice_PartitionsOnSameDisk_RunSmartctlOnce()
    {
        var (retriever, processRunner) = CreateRetriever();
        processRunner.Start("lsblk", "-no pkname /dev/sda1").Returns(_ => CreateHandle("sda\n"));
        processRunner.Start("lsblk", "-no pkname /dev/sda2").Returns(_ => CreateHandle("sda\n"));
        processRunner.Start("smartctl", "-a -j /dev/sda").Returns(_ => CreateHandle("""{"smart_status":{"passed":true}}"""));
        var cache = new Dictionary<string, string?>();

        var first = await retriever.GetHealthForDeviceAsync("/dev/sda1", cache, CancellationToken.None);
        var second = await retriever.GetHealthForDeviceAsync("/dev/sda2", cache, CancellationToken.None);

        Assert.That(first, Is.EqualTo("OK"));
        Assert.That(second, Is.EqualTo("OK"));
        processRunner.Received(1).Start("smartctl", "-a -j /dev/sda");
    }
}
