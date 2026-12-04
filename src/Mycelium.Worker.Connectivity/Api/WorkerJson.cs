using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mycelium.Worker.Connectivity.Api;

/// <summary>The API's wire format: camelCase properties and enums as strings (see the API's JsonOptions).</summary>
internal static class WorkerJson
{
    public static JsonSerializerOptions Options { get; } = Create();

    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
