using System.Text.Json.Serialization;

namespace Rainfall_API.Models;

public sealed class RainfallReadingsResponse
{
    [JsonPropertyName("meta")]
    public RainfallMetadata Metadata { get; init; } = new();

    [JsonPropertyName("items")]
    public IReadOnlyList<RainfallReading> Items { get; init; } = Array.Empty<RainfallReading>();
}
