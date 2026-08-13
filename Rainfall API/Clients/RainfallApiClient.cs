using System.Net.Http.Json;
using Rainfall_API.Models;

namespace Rainfall_API.Clients;

public sealed class RainfallApiClient : IRainfallApiClient, IDisposable
{
    private readonly HttpClient httpClient;

    public RainfallApiClient()
        : this(new HttpClient { BaseAddress = new Uri("https://environment.data.gov.uk/flood-monitoring/") })
    {
    }

    internal RainfallApiClient(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<ApiResult<RainfallReadingsResponse>> GetReadingsAsync(
        string stationId,
        IReadOnlyDictionary<string, string> query,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(stationId))
        {
            throw new ArgumentException("A station ID is required.", nameof(stationId));
        }

        var queryString = string.Join("&", query.Select(pair =>
            $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));
        var path = $"id/stations/{Uri.EscapeDataString(stationId)}/readings?{queryString}";
        using var response = await httpClient.GetAsync(path, cancellationToken);
        var body = await response.Content.ReadFromJsonAsync<RainfallReadingsResponse>(
            cancellationToken: cancellationToken);

        return new ApiResult<RainfallReadingsResponse>(response.StatusCode, body);
    }

    public void Dispose() => httpClient.Dispose();
}
