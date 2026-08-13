using System.Text.Json.Serialization;

namespace Rainfall_API.Clients;

internal sealed class ReadingsContract
{
    [JsonPropertyName("meta")]
    public MetadataContract Meta { get; init; } = new();

    [JsonPropertyName("items")]
    public IReadOnlyList<ReadingContract> Items { get; init; } = [];
}

internal sealed class MetadataContract
{
    [JsonPropertyName("publisher")]
    public string Publisher { get; init; } = string.Empty;

    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    [JsonPropertyName("offset")]
    public int? Offset { get; init; }
}

internal sealed class ReadingContract
{
    [JsonPropertyName("@id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("dateTime")]
    public DateTimeOffset DateTime { get; init; }

    [JsonPropertyName("measure")]
    public string Measure { get; init; } = string.Empty;

    [JsonPropertyName("value")]
    public double? Value { get; init; }
}
