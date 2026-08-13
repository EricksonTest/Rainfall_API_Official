using Rainfall_API.Domain;

namespace Rainfall_API.Drivers;

public interface IRainfallDriver
{
    Task<RainfallResponse> GetStationReadingsAsync(
        string stationReference,
        RainfallQuery query,
        CancellationToken cancellationToken = default);
}
