using System.Net;
using FluentAssertions;
using Rainfall_API.Context;
using Rainfall_API.Domain;
using Reqnroll;

namespace Rainfall_API.StepDefinitions;

[Binding]
public sealed class LiveCompatibilitySteps
{
    private readonly RainfallScenarioContext context;

    public LiveCompatibilitySteps(RainfallScenarioContext context) => this.context = context;

    [Given("the live rainfall station reference is {string}")]
    public void GivenTheLiveStationReferenceIs(string reference) =>
        context.Station = new RainfallStation(reference, true);

    [Then("the live rainfall request succeeds")]
    public void ThenTheLiveRequestSucceeds() => context.LastResponse.StatusCode.Should().Be(HttpStatusCode.OK);

    [Then("no more than {int} readings are returned by the live service")]
    public void ThenNoMoreThanReadingsAreReturned(int limit) =>
        context.LastResponse.Readings.Should().HaveCountLessThanOrEqualTo(limit);
}
