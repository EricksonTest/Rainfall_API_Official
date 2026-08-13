using System.Net;

namespace Rainfall_API.Domain;

public sealed record RainfallResponse(
    HttpStatusCode StatusCode,
    IReadOnlyList<RainfallReading> Readings,
    RainfallMetadata Metadata)
{
    public bool IsSuccess => (int)StatusCode is >= 200 and <= 299;
}
