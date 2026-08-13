using Rainfall_API.Context;
using Rainfall_API.Domain;
using Rainfall_API.Drivers;
using Reqnroll;

namespace Rainfall_API.StepDefinitions;

[Binding]
public sealed class ReadingQuerySteps
{
    private readonly IRainfallDriver driver;
    private readonly RainfallScenarioContext context;

    public ReadingQuerySteps(IRainfallDriver driver, RainfallScenarioContext context)
    {
        this.driver = driver;
        this.context = context;
    }

    [When("the consumer requests readings from that station")]
    [When("the consumer requests readings from the first station")]
    public Task WhenTheConsumerRequestsStationReadings() => RequestAsync(new RainfallQuery());

    [When("the consumer requests the most recent {int} readings")]
    public Task WhenTheConsumerRequestsMostRecentReadings(int limit) =>
        RequestAsync(new RainfallQuery { Limit = limit, SortDescending = true });

    [When("the consumer requests up to {int} readings")]
    public Task WhenTheConsumerRequestsUpToReadings(int limit) =>
        RequestAsync(new RainfallQuery { Limit = limit, SortDescending = true });

    [When("the consumer requests readings for 20 February 2024")]
    [When("the consumer requests readings for the later calendar date")]
    public Task WhenTheConsumerRequestsReadingsForTheDate() =>
        RequestAsync(new RainfallQuery { Date = new DateOnly(2024, 2, 20) });

    [When("the consumer requests readings since the checkpoint")]
    public Task WhenTheConsumerRequestsReadingsSinceTheCheckpoint() =>
        RequestAsync(new RainfallQuery { Since = context.Checkpoint });

    [When("the consumer requests readings since \"(.*)\"")]
    public Task WhenTheConsumerRequestsReadingsSince(DateTimeOffset checkpoint) =>
        RequestAsync(new RainfallQuery { Since = checkpoint });

    [When("the consumer retrieves that observation")]
    [When("the consumer retrieves the observation as JSON")]
    public Task WhenTheConsumerRetrievesTheObservation() =>
        RequestAsync(new RainfallQuery { SortDescending = true });

    [When("the consumer requests readings from 5 February through 7 February 2024")]
    public Task WhenTheConsumerRequestsTheDateRange() => RequestAsync(new RainfallQuery
    {
        StartDate = new DateOnly(2024, 2, 5),
        EndDate = new DateOnly(2024, 2, 7),
        SortDescending = true
    });

    [When("the consumer requests readings with an end date before the start date")]
    public Task WhenTheConsumerRequestsAnInvalidRange() => RequestAsync(new RainfallQuery
    {
        StartDate = new DateOnly(2024, 2, 7),
        EndDate = new DateOnly(2024, 2, 5)
    });

    [When("the consumer requests the latest rainfall state")]
    public Task WhenTheConsumerRequestsLatestState() => RequestAsync(new RainfallQuery { Latest = true });

    [When("the consumer retrieves two consecutive pages of {int} ordered readings")]
    public async Task WhenTheConsumerRetrievesTwoPages(int pageSize)
    {
        var first = await driver.GetStationReadingsAsync(
            context.SelectedStation.Reference,
            new RainfallQuery { Limit = pageSize, Offset = 0, SortDescending = true });
        var second = await driver.GetStationReadingsAsync(
            context.SelectedStation.Reference,
            new RainfallQuery { Limit = pageSize, Offset = pageSize, SortDescending = true });
        context.Query = new RainfallQuery { Limit = pageSize, Offset = pageSize, SortDescending = true };
        context.Response = new RainfallResponse(
            second.StatusCode,
            first.Readings.Concat(second.Readings).ToArray(),
            second.Metadata);
    }

    [When("the consumer retrieves the full measure description")]
    public Task WhenTheConsumerRetrievesTheMeasureDescription() => RequestAsync(new RainfallQuery());

    private async Task RequestAsync(RainfallQuery query)
    {
        context.Query = query;
        context.Response = await driver.GetStationReadingsAsync(context.SelectedStation.Reference, query);
    }
}
