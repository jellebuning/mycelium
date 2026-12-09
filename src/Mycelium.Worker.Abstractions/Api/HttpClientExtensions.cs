using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mycelium.Worker.Abstractions.Api;

/// <summary>
/// Calls to the device API with its wire format (camelCase properties, enums as strings, see the API's JsonOptions).
/// Every call fails with an <see cref="HttpRequestException"/> on a non-success status.
/// </summary>
public static class HttpClientExtensions
{
    private static readonly JsonSerializerOptions Options = CreateOptions();

    extension(HttpClient client)
    {
        public async Task PutJsonAsync<T>(string uri, T body, CancellationToken cancellationToken)
        {
            using var response = await client.PutAsJsonAsync(uri, body, Options, cancellationToken);
            response.EnsureSuccessStatusCode();
        }

        public async Task PostJsonAsync<T>(string uri, T body, CancellationToken cancellationToken)
        {
            using var response = await client.PostAsJsonAsync(uri, body, Options, cancellationToken);
            response.EnsureSuccessStatusCode();
        }

        public Task<T?> GetJsonAsync<T>(string uri, CancellationToken cancellationToken) =>
            client.GetFromJsonAsync<T>(uri, Options, cancellationToken);
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
