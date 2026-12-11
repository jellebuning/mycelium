using System.Text.Json;

namespace Mycelium.Api.IntegrationTests.Common;

public static class HttpContentExtensions
{
    extension(HttpContent content)
    {
        public Task<T?> DeserializeAsync<T>(CancellationToken cancellationToken = default, JsonSerializerOptions? serializerOptions = null)
        {
            var options = serializerOptions ?? new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return content.ReadFromJsonAsync<T>(options, cancellationToken);
        }
    }
}
