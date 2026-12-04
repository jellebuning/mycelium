using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Features.Jobs.UnitTests.TestSupport;

internal static class TestDevices
{
    public const int OrganisationId = 1;

    /// <summary>Adds a device of the test organisation that pinged at <paramref name="lastActive"/>.</summary>
    public static async Task<Device> AddAsync(AppDbContext dbContext, DateTime lastActive)
    {
        var device = Device.Register("Device", "refresh", lastActive);
        device.OrganisationId = OrganisationId;
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();
        return device;
    }
}
