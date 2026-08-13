using Rainfall_API.Models;

namespace Rainfall_API.Clients;

public interface IRainfallApiClient
{
    Task<ApiResult<RainfallReadingsResponse>> GetReadingsAsync(
        string stationId,
        IReadOnlyDictionary<string, string> query,
        CancellationToken cancellationToken = default);
}
