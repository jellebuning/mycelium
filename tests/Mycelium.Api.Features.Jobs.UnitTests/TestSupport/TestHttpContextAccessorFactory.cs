using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using NSubstitute;

namespace Mycelium.Api.Features.Jobs.UnitTests.TestSupport;

internal static class TestHttpContextAccessorFactory
{
    public static IHttpContextAccessor ForDevice(int deviceId)
    {
        var identity = new ClaimsIdentity([new Claim("Id", deviceId.ToString())]);
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(new DefaultHttpContext { User = new ClaimsPrincipal(identity) });
        return accessor;
    }
}
