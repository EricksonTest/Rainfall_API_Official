using System.Text.Json.Serialization;

namespace Rainfall_API.Models;

public sealed class RainfallReading
{
    [JsonPropertyName("@id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("dateTime")]
    public DateTimeOffset DateTime { get; init; }

    [JsonPropertyName("measure")]
    public string Measure { get; init; } = string.Empty;

    [JsonPropertyName("value")]
    public decimal Value { get; init; }
}
