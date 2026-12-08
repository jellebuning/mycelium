using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Auth;
using Mycelium.Worker.Connectivity.Configuration;

namespace Mycelium.Worker.Connectivity.Authentication;

/// <summary>Adds the bearer token to calls to the API and refreshes it once on an "Expired JWT" 401.</summary>
internal sealed class AuthenticationDelegatingHandler(CredentialStore credentials, ConnectivityOptions options) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Nothing to add before the device is registered, and the token never leaves the API.
        if (credentials.Current is not { } current || request.RequestUri?.Host != options.ApiBaseAddress.Host)
        {
            return await base.SendAsync(request, cancellationToken);
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", current.AccessToken);

        var response = await base.SendAsync(request, cancellationToken);
        if (response.StatusCode != HttpStatusCode.Unauthorized)
        {
            return response;
        }

        if (await response.Content.ReadAsStringAsync(cancellationToken) != "Expired JWT")
        {
            return response;
        }

        var tokens = await RefreshAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        return await base.SendAsync(request, cancellationToken);
    }

    private async Task<TokenDto> RefreshAsync(CancellationToken cancellationToken)
    {
        var current = credentials.Current!;
        var refresh = new HttpRequestMessage(HttpMethod.Post, new Uri(options.ApiBaseAddress, "api/v1/auth/refresh"))
        {
            Headers = { Authorization = new AuthenticationHeaderValue("Bearer", current.AccessToken) },
            Content = JsonContent.Create(new { current.AccessToken, current.RefreshToken })
        };

        var response = await base.SendAsync(refresh, cancellationToken);
        response.EnsureSuccessStatusCode();

        var tokens = await response.Content.ReadFromJsonAsync<TokenDto>(cancellationToken)
                     ?? throw new InvalidOperationException("The API returned no tokens.");
        await credentials.SaveTokensAsync(tokens);
        return tokens;
    }
}
