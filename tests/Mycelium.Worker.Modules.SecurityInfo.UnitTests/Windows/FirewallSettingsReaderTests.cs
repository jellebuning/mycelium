using Mycelium.Worker.Modules.SecurityInfo.Windows.Reading;
using Mycelium.Worker.Abstractions.Windows;
using NSubstitute;

namespace Mycelium.Worker.Modules.SecurityInfo.UnitTests.Windows;

public class FirewallSettingsReaderTests
{
    [Test]
    public void MapToFirewallSettings_AllProfilesEnabled_AllTrue()
    {
        var profiles = new List<(string? Name, string? Enabled)>
        {
            ("Domain", "1"),
            ("Private", "1"),
            ("Public", "1")
        };

        var result = FirewallSettingsReader.MapToFirewallSettings(profiles);

        Assert.That(result.DomainFirewallEnabled, Is.True);
        Assert.That(result.PrivateFirewallEnabled, Is.True);
        Assert.That(result.PublicFirewallEnabled, Is.True);
    }

    [Test]
    public void MapToFirewallSettings_ProfilesDisabledOrNotOne_AllFalse()
    {
        var profiles = new List<(string? Name, string? Enabled)>
        {
            ("Domain", "0"),
            ("Private", null),
            ("Public", "not-a-flag")
        };

        var result = FirewallSettingsReader.MapToFirewallSettings(profiles);

        Assert.That(result.DomainFirewallEnabled, Is.False);
        Assert.That(result.PrivateFirewallEnabled, Is.False);
        Assert.That(result.PublicFirewallEnabled, Is.False);
    }

    [Test]
    public void MapToFirewallSettings_MixedProfileStates_MapsIndependently()
    {
        var profiles = new List<(string? Name, string? Enabled)>
        {
            ("Domain", "1"),
            ("Private", "0"),
            ("Public", "1")
        };

        var result = FirewallSettingsReader.MapToFirewallSettings(profiles);

        Assert.That(result.DomainFirewallEnabled, Is.True);
        Assert.That(result.PrivateFirewallEnabled, Is.False);
        Assert.That(result.PublicFirewallEnabled, Is.True);
    }

    [Test]
    public void Retrieve_QueriesWmiAndMapsProfiles()
    {
        var wmiQueryService = Substitute.For<IWmiQueryService>();
        wmiQueryService.Query("SELECT * FROM MSFT_NetFirewallProfile", @"\\.\root\StandardCimv2")
            .Returns(new List<IReadOnlyDictionary<string, object?>>
            {
                new Dictionary<string, object?> { ["Name"] = "Domain", ["Enabled"] = "1" },
                new Dictionary<string, object?> { ["Name"] = "Private", ["Enabled"] = "0" },
                new Dictionary<string, object?> { ["Name"] = "Public", ["Enabled"] = "1" }
            });

        var reader = new FirewallSettingsReader(wmiQueryService);

        var result = reader.Read();

        Assert.That(result.DomainFirewallEnabled, Is.True);
        Assert.That(result.PrivateFirewallEnabled, Is.False);
        Assert.That(result.PublicFirewallEnabled, Is.True);
    }

    [Test]
    public void Retrieve_MissingEnabledProperty_TreatedAsNotEnabled()
    {
        var wmiQueryService = Substitute.For<IWmiQueryService>();
        wmiQueryService.Query(Arg.Any<string>(), Arg.Any<string?>())
            .Returns(new List<IReadOnlyDictionary<string, object?>>
            {
                new Dictionary<string, object?> { ["Name"] = "Domain" },
                new Dictionary<string, object?> { ["Name"] = "Private" },
                new Dictionary<string, object?> { ["Name"] = "Public" }
            });

        var reader = new FirewallSettingsReader(wmiQueryService);

        var result = reader.Read();

        Assert.That(result.DomainFirewallEnabled, Is.False);
        Assert.That(result.PrivateFirewallEnabled, Is.False);
        Assert.That(result.PublicFirewallEnabled, Is.False);
    }
}
