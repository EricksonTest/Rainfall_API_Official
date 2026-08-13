using System.Net;
using Rainfall_API.Clients;
using Rainfall_API.Domain;

namespace Rainfall_API.Support.TestData;

public sealed class InMemoryRainfallApiClient : IRainfallApiClient, IRainfallTestData
{
    private readonly Dictionary<string, RainfallStation> stations = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<RainfallReading> readings = [];

    public void AddStation(RainfallStation station) => stations[station.Reference] = station;

    public void AddReadings(IEnumerable<RainfallReading> items) => readings.AddRange(items);

    public IReadOnlyList<RainfallReading> ReadingsFor(string stationReference) =>
        readings.Where(item => item.Measure.StationReference.Equals(stationReference, StringComparison.OrdinalIgnoreCase))
            .ToArray();

    public Task<RainfallResponse> GetStationReadingsAsync(
        string stationReference,
        RainfallQuery query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!stations.TryGetValue(stationReference, out var station))
        {
            return Task.FromResult(Response(HttpStatusCode.NotFound, [], query));
        }

        if (!station.MeasuresRainfall)
        {
            return Task.FromResult(Response(HttpStatusCode.OK, [], query));
        }

        IEnumerable<RainfallReading> selected = ReadingsFor(stationReference);
        if (query.Date is not null)
        {
            selected = selected.Where(item => DateOnly.FromDateTime(item.DateTime.UtcDateTime) == query.Date);
        }

        if (query.StartDate is not null)
        {
            selected = selected.Where(item => DateOnly.FromDateTime(item.DateTime.UtcDateTime) >= query.StartDate);
        }

        if (query.EndDate is not null)
        {
            selected = selected.Where(item => DateOnly.FromDateTime(item.DateTime.UtcDateTime) <= query.EndDate);
        }

        if (query.StartDate is not null && query.EndDate is not null && query.EndDate < query.StartDate)
        {
            return Task.FromResult(Response(HttpStatusCode.BadRequest, [], query));
        }

        if (query.Since is not null)
        {
            selected = selected.Where(item => item.DateTime > query.Since);
        }

        if (query.SortDescending)
        {
            selected = selected.OrderByDescending(item => item.DateTime);
        }

        if (query.Latest)
        {
            selected = selected.GroupBy(item => item.Measure.Id)
                .Select(group => group.MaxBy(item => item.DateTime)!);
        }

        if (query.Offset is not null) selected = selected.Skip(query.Offset.Value);
        if (query.Limit is not null) selected = selected.Take(query.Limit.Value);

        return Task.FromResult(Response(HttpStatusCode.OK, selected.ToArray(), query));
    }

    private static RainfallResponse Response(
        HttpStatusCode statusCode,
        IReadOnlyList<RainfallReading> items,
        RainfallQuery query) =>
        new(statusCode, items, new RainfallMetadata("Environment Agency", query.Limit, query.Offset));
}
