using Rainfall_API.Clients;
using Rainfall_API.Domain;

namespace Rainfall_API.Drivers;

public sealed class RainfallDriver : IRainfallDriver
{
    private readonly IRainfallApiClient client;

    public RainfallDriver(IRainfallApiClient client) => this.client = client;

    public Task<RainfallResponse> GetStationReadingsAsync(
        string stationReference,
        RainfallQuery query,
        CancellationToken cancellationToken = default) =>
        client.GetStationReadingsAsync(stationReference, query, cancellationToken);
}
