using Rainfall_API.Context;
using Rainfall_API.Domain;
using Rainfall_API.Support.TestData;
using Reqnroll;

namespace Rainfall_API.StepDefinitions;

[Binding]
public sealed class StationSteps
{
    private static readonly DateTimeOffset FixtureTime = new(2024, 2, 20, 12, 0, 0, TimeSpan.Zero);
    private readonly RainfallScenarioContext context;
    private readonly IRainfallTestData testData;

    public StationSteps(RainfallScenarioContext context, IRainfallTestData testData)
    {
        this.context = context;
        this.testData = testData;
    }

    [Given("an operational rainfall station has recent readings")]
    public void GivenAnOperationalStationHasRecentReadings() => AddOperationalStation(6);

    [Given("an operational rainfall station has more than {int} readings")]
    public void GivenAnOperationalStationHasMoreThanReadings(int limit) => AddOperationalStation(limit + 5);

    [Given("a rainfall station has exactly {int} eligible readings")]
    public void GivenAStationHasExactlyEligibleReadings(int count) => AddOperationalStation(count);

    [Given("two rainfall stations reported readings at the same time")]
    public void GivenTwoStationsReportedAtTheSameTime()
    {
        AddOperationalStation(3);
        context.OtherStation = new RainfallStation("SECOND", true);
        testData.AddStation(context.OtherStation);
        testData.AddReadings(RainfallFixtureFactory.Series(context.OtherStation.Reference, 3, FixtureTime));
    }

    [Given("no station exists with the requested reference")]
    public void GivenNoStationExists() => context.Station = new RainfallStation("UNKNOWN", true);

    [Given("a known monitoring station does not measure rainfall")]
    public void GivenAKnownStationDoesNotMeasureRainfall()
    {
        context.Station = new RainfallStation("LEVEL-ONLY", false);
        testData.AddStation(context.Station);
    }

    [Given("a rainfall station has readings before, during, and after 20 February 2024")]
    public void GivenReadingsSurroundTheSelectedDate()
    {
        AddStation();
        var items = new[]
        {
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 19, 23, 45, 0, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 20, 0, 0, 0, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 20, 12, 0, 0, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 20, 23, 45, 0, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 21, 0, 0, 0, TimeSpan.Zero))
        };
        testData.AddReadings(items);
        context.EligibleReadings = items.Where(item => item.DateTime.UtcDateTime.Date == new DateTime(2024, 2, 20)).ToArray();
    }

    [Given("a station has readings immediately before and after midnight UTC")]
    public void GivenReadingsSurroundMidnight()
    {
        AddStation();
        testData.AddReadings([
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 19, 23, 59, 59, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 20, 0, 0, 0, TimeSpan.Zero))
        ]);
    }

    [Given("the consumer's checkpoint is \"(.*)\"")]
    public void GivenTheCheckpointIs(DateTimeOffset checkpoint) => context.Checkpoint = checkpoint;

    [Given("the selected station has readings before and after the checkpoint")]
    public void GivenReadingsSurroundTheCheckpoint()
    {
        AddStation();
        var checkpoint = context.Checkpoint!.Value;
        var items = new[]
        {
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, checkpoint.AddMinutes(-15)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, checkpoint.AddMinutes(15)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, checkpoint.AddMinutes(30))
        };
        testData.AddReadings(items);
        context.EligibleReadings = items.Where(item => item.DateTime > checkpoint).ToArray();
    }

    [Given("a rainfall reading occurred at \"(.*)\"")]
    public void GivenAReadingOccurredAt(DateTimeOffset timestamp)
    {
        AddStation();
        context.Checkpoint = timestamp;
        testData.AddReadings([RainfallFixtureFactory.Reading(context.SelectedStation.Reference, timestamp)]);
    }

    [Given("another reading occurred after \"(.*)\"")]
    public void GivenAnotherReadingOccurredAfter(DateTimeOffset timestamp)
    {
        var reading = RainfallFixtureFactory.Reading(context.SelectedStation.Reference, timestamp.AddMinutes(15));
        testData.AddReadings([reading]);
        context.EligibleReadings = [reading];
    }

    [Given("a station recorded no rainfall during an observation period")]
    public void GivenAStationRecordedNoRainfall()
    {
        AddStation();
        testData.AddReadings([RainfallFixtureFactory.Reading(context.SelectedStation.Reference, FixtureTime, 0)]);
    }

    [Given("a rainfall observation has a non-numeric unavailable value")]
    public void GivenAnObservationIsUnavailable()
    {
        AddStation();
        testData.AddReadings([
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, FixtureTime, null),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, FixtureTime.AddMinutes(-15), 0.4)
        ]);
    }

    [Given("a station has readings before, within, and after 5 to 7 February 2024")]
    public void GivenReadingsSurroundADateRange()
    {
        AddStation();
        var items = new[]
        {
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 4, 23, 45, 0, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 5, 0, 0, 0, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 6, 12, 0, 0, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 7, 23, 45, 0, TimeSpan.Zero)),
            RainfallFixtureFactory.Reading(context.SelectedStation.Reference, new DateTimeOffset(2024, 2, 8, 0, 0, 0, TimeSpan.Zero))
        };
        testData.AddReadings(items);
        context.EligibleReadings = items.Skip(1).Take(3).ToArray();
    }

    [Given("each included rainfall measure has multiple readings")]
    public void GivenEachMeasureHasMultipleReadings()
    {
        AddStation();
        var first = RainfallFixtureFactory.Measure(context.SelectedStation.Reference);
        var second = first with { Id = first.Id + "-secondary", Qualifier = "Storage Raingauge" };
        var items = new[]
        {
            RainfallFixtureFactory.Reading(first, FixtureTime.AddMinutes(-30), 0.1),
            RainfallFixtureFactory.Reading(first, FixtureTime, 0.2),
            RainfallFixtureFactory.Reading(second, FixtureTime.AddMinutes(-45), 0.3),
            RainfallFixtureFactory.Reading(second, FixtureTime.AddMinutes(-15), 0.4)
        };
        testData.AddReadings(items);
        context.EligibleReadings = [items[1], items[3]];
    }

    [Given("at least {int} rainfall readings are eligible")]
    public void GivenAtLeastReadingsAreEligible(int count) => AddOperationalStation(count);

    [Given("a tipping-bucket rainfall measure is available")]
    public void GivenATippingBucketMeasureIsAvailable()
    {
        AddStation();
        testData.AddReadings([RainfallFixtureFactory.Reading(context.SelectedStation.Reference, FixtureTime)]);
    }

    private void AddOperationalStation(int readingCount)
    {
        AddStation();
        var items = RainfallFixtureFactory.Series(context.SelectedStation.Reference, readingCount, FixtureTime);
        testData.AddReadings(items);
        context.EligibleReadings = items;
    }

    private void AddStation()
    {
        if (context.Station is not null) return;
        context.Station = new RainfallStation("FIXTURE-3680", true);
        testData.AddStation(context.Station);
    }
}
