using System.Net;
using FluentAssertions;
using Rainfall_API.Models;
using Rainfall_API.Support;

namespace Rainfall_API.StepDefinitions;

[Binding]
public sealed class RainfallAssertionSteps
{
    private readonly RainfallScenarioContext context;

    public RainfallAssertionSteps(RainfallScenarioContext context) => this.context = context;

    private IReadOnlyList<RainfallReading> Readings => context.Response.Items;

    [Then(@"the request is successful")]
    public void ThenTheRequestIsSuccessful() => context.Result.StatusCode.Should().Be(HttpStatusCode.OK);

    [Then(@"at most (\d+) readings are returned")]
    public void ThenAtMostReadingsAreReturned(int limit) => Readings.Should().HaveCountLessThanOrEqualTo(limit);

    [Then(@"at least one reading is returned")]
    public void ThenAtLeastOneReadingIsReturned() => Readings.Should().NotBeEmpty();

    [Then(@"the response metadata limit is (\d+)")]
    public void ThenTheMetadataLimitIs(int limit) => context.Response.Metadata.Limit.Should().Be(limit);

    [Then(@"the publisher is the Environment Agency")]
    public void ThenThePublisherIsCorrect() =>
        context.Response.Metadata.Publisher.Should().Be("Environment Agency");

    [Then(@"every reading has an identifier")]
    public void ThenEveryReadingHasAnIdentifier() =>
        Readings.Should().OnlyContain(item => !string.IsNullOrWhiteSpace(item.Id));

    [Then(@"every reading has a measurement date")]
    public void ThenEveryReadingHasADate() =>
        Readings.Should().OnlyContain(item => item.DateTime != default);

    [Then(@"every reading has a rainfall measure")]
    public void ThenEveryReadingIsRainfall() =>
        Readings.Should().OnlyContain(item =>
            item.Measure.Contains("rainfall", StringComparison.OrdinalIgnoreCase));

    [Then(@"every reading belongs to the requested station")]
    public void ThenEveryReadingBelongsToStation() =>
        Readings.Should().OnlyContain(item =>
            item.Measure.Contains(context.StationId, StringComparison.OrdinalIgnoreCase));

    [Then(@"every reading has a non-negative value")]
    public void ThenEveryValueIsNonNegative() =>
        Readings.Should().OnlyContain(item => item.Value >= 0);

    [Then(@"the readings are ordered newest first")]
    public void ThenReadingsAreNewestFirst() =>
        Readings.Select(item => item.DateTime).Should().BeInDescendingOrder();

    [Then(@"every reading is within the requested dates")]
    public void ThenEveryReadingIsWithinTheRequestedDates()
    {
        var start = context.RequestedStartDate!.Value;
        var end = context.RequestedEndDate!.Value;
        Readings.Should().OnlyContain(item =>
            DateOnly.FromDateTime(item.DateTime.UtcDateTime) >= start &&
            DateOnly.FromDateTime(item.DateTime.UtcDateTime) <= end);
    }
}
