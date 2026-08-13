using Rainfall_API.Domain;

namespace Rainfall_API.Clients;

public interface IRainfallApiClient
{
    Task<RainfallResponse> GetStationReadingsAsync(
        string stationReference,
        RainfallQuery query,
        CancellationToken cancellationToken = default);
}
