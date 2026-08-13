using System.Net.Http.Json;
using System.Globalization;
using Rainfall_API.Configuration;
using Rainfall_API.Domain;

namespace Rainfall_API.Clients;

public sealed class RainfallApiClient : IRainfallApiClient
{
    private readonly HttpClient httpClient;

    public RainfallApiClient(HttpClient httpClient, RainfallApiOptions options)
    {
        this.httpClient = httpClient;
        this.httpClient.BaseAddress ??= options.BaseAddress;
    }

    public async Task<RainfallResponse> GetStationReadingsAsync(
        string stationReference,
        RainfallQuery query,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(stationReference))
        {
            throw new ArgumentException("A station reference is required.", nameof(stationReference));
        }

        var parameters = BuildQuery(query);
        var queryString = string.Join("&", parameters.Select(pair =>
            $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));
        var path = $"id/stations/{Uri.EscapeDataString(stationReference)}/readings?{queryString}";
        using var response = await httpClient.GetAsync(path, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return new RainfallResponse(response.StatusCode, [], new RainfallMetadata(string.Empty));
        }

        var body = await response.Content.ReadFromJsonAsync<ReadingsContract>(cancellationToken: cancellationToken)
                   ?? throw new InvalidDataException("The rainfall API returned an empty JSON response.");
        var readings = body.Items.Select(item => new RainfallReading(
            item.Id,
            item.DateTime,
            CreateMeasure(item.Measure, stationReference),
            item.Value)).ToArray();

        return new RainfallResponse(
            response.StatusCode,
            readings,
            new RainfallMetadata(body.Meta.Publisher, body.Meta.Limit, body.Meta.Offset));
    }

    private static Dictionary<string, string> BuildQuery(RainfallQuery query)
    {
        var parameters = new Dictionary<string, string>();
        if (query.Limit is not null) parameters["_limit"] = query.Limit.Value.ToString(CultureInfo.InvariantCulture);
        if (query.Offset is not null) parameters["_offset"] = query.Offset.Value.ToString(CultureInfo.InvariantCulture);
        if (query.SortDescending) parameters["_sorted"] = string.Empty;
        if (query.Latest) parameters["latest"] = string.Empty;
        if (query.Date is not null) parameters["date"] = query.Date.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (query.StartDate is not null) parameters["startdate"] = query.StartDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (query.EndDate is not null) parameters["enddate"] = query.EndDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (query.Since is not null) parameters["since"] = query.Since.Value.ToString("O", CultureInfo.InvariantCulture);
        return parameters;
    }

    private static RainfallMeasure CreateMeasure(string measureId, string stationReference) =>
        new(measureId, stationReference, "rainfall", "Tipping Bucket Raingauge", "mm", 900, "total");
}
