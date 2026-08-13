using Rainfall_API.Domain;

namespace Rainfall_API.Support.TestData;

public static class RainfallFixtureFactory
{
    public static RainfallMeasure Measure(string stationReference) => new(
        $"https://environment.data.gov.uk/flood-monitoring/id/measures/{stationReference}-rainfall-tipping_bucket_raingauge-t-15_min-mm",
        stationReference,
        "rainfall",
        "Tipping Bucket Raingauge",
        "mm",
        900,
        "total");

    public static RainfallReading Reading(
        string stationReference,
        DateTimeOffset dateTime,
        double? value = 0.2)
    {
        return Reading(Measure(stationReference), dateTime, value);
    }

    public static RainfallReading Reading(
        RainfallMeasure measure,
        DateTimeOffset dateTime,
        double? value = 0.2)
    {
        return new RainfallReading(
            $"https://environment.data.gov.uk/flood-monitoring/data/readings/{measure.StationReference}/{dateTime:yyyy-MM-ddTHH-mm-ssZ}",
            dateTime,
            measure,
            value);
    }

    public static IReadOnlyList<RainfallReading> Series(
        string stationReference,
        int count,
        DateTimeOffset newest) =>
        Enumerable.Range(0, count)
            .Select(index => Reading(stationReference, newest.AddMinutes(-15 * index), index / 10d))
            .ToArray();
}
