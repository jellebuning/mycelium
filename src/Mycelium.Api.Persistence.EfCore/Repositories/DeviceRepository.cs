using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Repositories;

public sealed class DeviceRepository(AppDbContext dbContext) : IDeviceRepository
{
    public Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Devices.AnyAsync(device => device.Id == id, cancellationToken);

    public Task<Device?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Devices.FirstOrDefaultAsync(device => device.Id == id, cancellationToken);

    public Task<Device?> GetByIdWithInformationAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Devices
            .Include(device => device.DeviceInformation)
            .FirstOrDefaultAsync(device => device.Id == id, cancellationToken);

    public Task<Device?> GetByIdWithDisksAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Devices
            .Include(device => device.Disks)
            .FirstOrDefaultAsync(device => device.Id == id, cancellationToken);

    public Task<Device?> GetByIdWithSecurityAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Devices
            .Include(device => device.DeviceSecurity)
            .FirstOrDefaultAsync(device => device.Id == id, cancellationToken);

    public Task<Device?> GetByIdWithSoftwareAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Devices
            .Include(device => device.Software)
            .FirstOrDefaultAsync(device => device.Id == id, cancellationToken);

    public Task<Device?> GetByIdAndOrganisationIdAsync(int id, int organisationId, CancellationToken cancellationToken = default) =>
        dbContext.Devices.FirstOrDefaultAsync(
            device => device.Id == id && device.OrganisationId == organisationId,
            cancellationToken);

    public Task<List<Device>> GetByOrganisationIdAsync(int organisationId, CancellationToken cancellationToken = default) =>
        dbContext.Devices
            .Where(device => device.OrganisationId == organisationId)
            .ToListAsync(cancellationToken);
}
