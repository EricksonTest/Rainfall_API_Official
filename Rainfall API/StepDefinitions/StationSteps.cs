using Rainfall_API.Support;

namespace Rainfall_API.StepDefinitions;

[Binding]
public sealed class StationSteps
{
    private readonly RainfallScenarioContext context;

    public StationSteps(RainfallScenarioContext context) => this.context = context;

    [Given(@"a rainfall measurement station ID ""([^""]+)""")]
    public void GivenARainfallMeasurementStationId(string stationId) => context.StationId = stationId;
}
