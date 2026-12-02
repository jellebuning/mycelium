using System.Text.Json;

namespace Mycelium.WorkerService.Common.Api.Extensions;

public static class HttpContentExtensions
{
    public static Task<T?> DeserializeAsync<T>(this HttpContent content, CancellationToken cancellationToken = default, JsonSerializerOptions? serializerOptions = null)
    {
        var options = serializerOptions ?? new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return content.ReadFromJsonAsync<T>(options, cancellationToken);
    }
}