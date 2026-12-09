using System.Security.Claims;

namespace Mycelium.Api.Features.Devices.Common;

public static class ClaimsPrincipalExtensions
{
    extension(ClaimsPrincipal identity)
    {
        public int GetId()
        {
            var idClaim = identity.Claims.Single(x => x.Type == "Id").Value;
            return int.Parse(idClaim);
        }
    }
}
