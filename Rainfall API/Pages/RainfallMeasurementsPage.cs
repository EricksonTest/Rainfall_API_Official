using Rainfall_API.Clients;
using Rainfall_API.Models;

namespace Rainfall_API.Pages;

public sealed class RainfallMeasurementsPage : IDisposable
{
    private readonly RainfallApiClient client = new();

    public ApiResult<RainfallReadingsResponse>? LastResult { get; private set; }

    public Task RequestLatestAsync(string stationId, int limit) =>
        RequestAsync(stationId, new Dictionary<string, string>
        {
            ["_limit"] = limit.ToString(),
            ["_sorted"] = string.Empty
        });

    public Task RequestForDateAsync(string stationId, DateOnly date, int limit = 100) =>
        RequestAsync(stationId, new Dictionary<string, string>
        {
            ["startdate"] = date.ToString("yyyy-MM-dd"),
            ["enddate"] = date.ToString("yyyy-MM-dd"),
            ["_limit"] = limit.ToString()
        });

    public Task RequestForRangeAsync(string stationId, DateOnly start, DateOnly end, int limit = 100) =>
        RequestAsync(stationId, new Dictionary<string, string>
        {
            ["startdate"] = start.ToString("yyyy-MM-dd"),
            ["enddate"] = end.ToString("yyyy-MM-dd"),
            ["_limit"] = limit.ToString(),
            ["_sorted"] = string.Empty
        });

    private async Task RequestAsync(string stationId, IReadOnlyDictionary<string, string> query) =>
        LastResult = await client.GetReadingsAsync(stationId, query);

    public void Dispose() => client.Dispose();
}
