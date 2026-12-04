using System.Globalization;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Worker.Abstractions.Windows;
using Mycelium.Worker.Modules.SecurityInfo.Abstractions.Reading;

namespace Mycelium.Worker.Modules.SecurityInfo.Windows.Reading;

#pragma warning disable CA1416
public sealed class WindowsSecurityInfoReader(IWmiQueryService wmiQueryService, IFirewallSettingsReader firewallSettingsReader) : ISecurityInfoReader
{
    public SecurityDto Read()
    {
        const string defenderScope = @"\\.\root\Microsoft\Windows\Defender";
        const string computerStatusKey = "MSFT_MpComputerStatus";

        var managementBaseObject = wmiQueryService.Query("SELECT * FROM " + computerStatusKey, defenderScope).Single();

        return new SecurityDto
        {
            AntivirusEnabled = managementBaseObject["AntivirusEnabled"] is true,
            LastAntivirusUpdate = ParseExact(managementBaseObject["AntivirusSignatureLastUpdated"]),
            LastAntispywareUpdate = ParseExact(managementBaseObject["AntispywareSignatureLastUpdated"]),
            RealTimeProtectionEnabled = managementBaseObject["RealTimeProtectionEnabled"] is true,
            NisEnabled = managementBaseObject["NISEnabled"] is true,
            TamperProtectionEnabled = managementBaseObject["IsTamperProtected"] is true,
            AntispywareEnabled = managementBaseObject["AntispywareEnabled"] is true,
            IsVirtualMachine = managementBaseObject["IsVirtualMachine"] is true,
            LastSecurityScanDto = new LastSecurityScanDto
            {
                // TODO: fix, cant find the properties
                // LastScan = ParseExact(managementBaseObject["QuickScanStartTime"]),
                // Duration = ParseExact(managementBaseObject["QuickScanEndTime"]) - ParseExact(managementBaseObject["QuickScanStartTime"])
            },
            FirewallSettingsDto = firewallSettingsReader.Read()
        };
    }

    internal static DateTime ParseExact(object? mo)
    {
        return DateTime.ParseExact(mo?.ToString() ?? string.Empty, "yyyyMMddHHmmss.ffffff'+000'", CultureInfo.InvariantCulture);
    }
}
