using System.Text.Json.Serialization;

namespace Rainfall_API.Models;

public sealed class RainfallMetadata
{
    [JsonPropertyName("publisher")]
    public string Publisher { get; init; } = string.Empty;

    [JsonPropertyName("limit")]
    public int? Limit { get; init; }
}
