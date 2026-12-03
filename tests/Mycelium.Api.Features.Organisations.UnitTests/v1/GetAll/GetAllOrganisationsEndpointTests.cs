using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Organisations.v1.GetAll;
using Mycelium.Api.Features.Organisations.v1.GetAll.Dto;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Organisations.UnitTests.v1.GetAll;

public class GetAllOrganisationsEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new GetAllOrganisationsQuery();
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<List<OrganisationDto>>>(new List<OrganisationDto>()));

        var result = await GetAllOrganisationsEndpoint.HandleAsync(mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<List<OrganisationDto>>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new GetAllOrganisationsQuery();
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<List<OrganisationDto>>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await GetAllOrganisationsEndpoint.HandleAsync(mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
