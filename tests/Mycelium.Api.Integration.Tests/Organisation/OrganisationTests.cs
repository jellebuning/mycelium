using Mycelium.Api.Features.Organisations.v1.GetAll.Dto;
using Mycelium.Api.IntegrationTests.Common;
using NUnit.Framework;

namespace Mycelium.Api.IntegrationTests.Organisation;

public class OrganisationTests
{
    [Test]
    public async Task Authorized_GetAll_ShouldReturnOK()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        
        var result = await scope.Client.GetAsync("/api/v1/organisations");
        
        result.ShouldBeOk();
    }

    [Test]
    public async Task UnAuthorized_GetAll_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();
        var result = await scope.Client.GetAsync("/api/v1/organisations");
        result.ShouldBeUnauthorized();
    }

    [Test]
    public async Task Authorized_GetAll_ShouldOnlyReturnTheCallersOrganisation()
    {
        await using var scope = await new TestScope().AuthenticateAsUserAsync();
        var foreign = await scope.Fixture.AddOrganisationAsync(Guid.NewGuid());

        var result = await scope.Client.GetAsync("/api/v1/organisations");

        var organisations = await result.ShouldDeserializeTo<List<OrganisationDto>>();
        Assert.That(organisations.Select(organisation => organisation.Id), Is.EqualTo(new[] { scope.User!.OrganisationId }));
        Assert.That(organisations.Any(organisation => organisation.Hash == foreign.Hash), Is.False);
    }
}
