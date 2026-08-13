using Rainfall_API.Support;

namespace Rainfall_API.StepDefinitions;

[Binding]
public sealed class RainfallRequestSteps
{
    private readonly RainfallScenarioContext context;

    public RainfallRequestSteps(RainfallScenarioContext context) => this.context = context;

    [When(@"I request the latest (\d+) rainfall readings")]
    public Task WhenIRequestLatestReadings(int limit) =>
        context.MeasurementsPage.RequestLatestAsync(context.StationId, limit);

    [When(@"I request rainfall readings for (\d+) days ago")]
    public Task WhenIRequestReadingsForDaysAgo(int daysAgo)
    {
        var date = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-daysAgo));
        context.RequestedStartDate = date;
        context.RequestedEndDate = date;
        return context.MeasurementsPage.RequestForDateAsync(context.StationId, date);
    }

    [When(@"I request rainfall readings from (\d+) days ago through today")]
    public Task WhenIRequestReadingsForRange(int daysAgo)
    {
        var start = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-daysAgo));
        var end = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        context.RequestedStartDate = start;
        context.RequestedEndDate = end;
        return context.MeasurementsPage.RequestForRangeAsync(context.StationId, start, end);
    }
}
