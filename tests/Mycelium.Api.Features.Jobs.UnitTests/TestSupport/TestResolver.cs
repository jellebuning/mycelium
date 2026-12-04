using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;

namespace Mycelium.Api.Features.Jobs.UnitTests.TestSupport;

internal static class TestResolver
{
    public static JobDefinitionResolver Create(AppDbContext dbContext) => new(
        new JobDefinitionRepository(dbContext),
        new DeviceJobOverrideRepository(dbContext),
        new UnitOfWork(dbContext));
}
