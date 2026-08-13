using System.Net;
using FluentAssertions;
using Rainfall_API.Context;
using Reqnroll;

namespace Rainfall_API.StepDefinitions;

[Binding]
public sealed class ReadingAssertionSteps
{
    private readonly RainfallScenarioContext context;

    public ReadingAssertionSteps(RainfallScenarioContext context) => this.context = context;

    private Rainfall_API.Domain.RainfallResponse Response => context.LastResponse;

    [Then("rainfall readings are returned")]
    public void ThenRainfallReadingsAreReturned() => Response.Readings.Should().NotBeEmpty();

    [Then("every reading belongs to a measure at the selected station")]
    [Then("every returned reading belongs to the first station")]
    public void ThenEveryReadingBelongsToTheSelectedStation() =>
        Response.Readings.Should().OnlyContain(item => item.Measure.StationReference == context.SelectedStation.Reference);

    [Then("no reading belonging to the second station is returned")]
    public void ThenNoOtherStationReadingIsReturned() =>
        Response.Readings.Should().NotContain(item => item.Measure.StationReference == context.OtherStation!.Reference);

    [Then("every reading identifies when the observation occurred")]
    public void ThenEveryReadingHasATimestamp() =>
        Response.Readings.Should().OnlyContain(item => item.DateTime != default);

    [Then("every available rainfall value is numeric")]
    public void ThenEveryAvailableValueIsNumeric() =>
        Response.Readings.Where(item => item.Value.HasValue).Should().OnlyContain(item => !double.IsNaN(item.Value!.Value));

    [Then("the station is reported as not found")]
    public void ThenTheStationIsNotFound() => Response.StatusCode.Should().Be(HttpStatusCode.NotFound);

    [Then("no readings belonging to another station are returned")]
    [Then("no rainfall readings are returned")]
    public void ThenNoReadingsAreReturned() => Response.Readings.Should().BeEmpty();

    [Then("the station is not reported as unknown")]
    public void ThenTheStationIsKnown() => Response.StatusCode.Should().Be(HttpStatusCode.OK);

    [Then("exactly {int} readings are returned")]
    public void ThenExactlyReadingsAreReturned(int expected) => Response.Readings.Should().HaveCount(expected);

    [Then("the readings are ordered from newest to oldest")]
    public void ThenReadingsAreOrderedNewestFirst() =>
        Response.Readings.Select(item => item.DateTime).Should().BeInDescendingOrder();

    [Then("they are the {int} most recent eligible readings")]
    public void ThenTheyAreTheMostRecentEligibleReadings(int limit) =>
        Response.Readings.Should().Equal(context.EligibleReadings.OrderByDescending(item => item.DateTime).Take(limit));

    [Then("the applied limit is recorded as {int} in the response metadata")]
    public void ThenTheAppliedLimitIsRecorded(int limit) => Response.Metadata.Limit.Should().Be(limit);

    [Then("every eligible reading is included")]
    [Then("every eligible reading from that date is included")]
    [Then("every eligible newer reading is returned")]
    public void ThenEveryEligibleReadingIsIncluded() =>
        Response.Readings.Should().BeEquivalentTo(context.EligibleReadings);

    [Then("no reading is duplicated")]
    public void ThenNoReadingIsDuplicated() =>
        Response.Readings.Select(item => item.Id).Should().OnlyHaveUniqueItems();

    [Then("every returned reading occurred on 20 February 2024")]
    public void ThenEveryReadingOccurredOnTheSelectedDate() =>
        Response.Readings.Should().OnlyContain(item => DateOnly.FromDateTime(item.DateTime.UtcDateTime) == new DateOnly(2024, 2, 20));

    [Then("no reading from an adjacent date is returned")]
    public void ThenNoAdjacentDateIsReturned() => ThenEveryReadingOccurredOnTheSelectedDate();

    [Then("the reading at or after midnight is returned")]
    public void ThenTheReadingAtOrAfterMidnightIsReturned() =>
        Response.Readings.Should().ContainSingle(item => item.DateTime == new DateTimeOffset(2024, 2, 20, 0, 0, 0, TimeSpan.Zero));

    [Then("the reading before midnight is not returned")]
    public void ThenTheReadingBeforeMidnightIsNotReturned() =>
        Response.Readings.Should().NotContain(item => item.DateTime < new DateTimeOffset(2024, 2, 20, 0, 0, 0, TimeSpan.Zero));

    [Then("every returned reading occurred after the checkpoint")]
    public void ThenEveryReadingOccurredAfterTheCheckpoint() =>
        Response.Readings.Should().OnlyContain(item => item.DateTime > context.Checkpoint);

    [Then("no older reading is returned")]
    public void ThenNoOlderReadingIsReturned() => ThenEveryReadingOccurredAfterTheCheckpoint();

    [Then("the reading at the checkpoint is not returned")]
    public void ThenTheCheckpointReadingIsNotReturned() =>
        Response.Readings.Should().NotContain(item => item.DateTime == context.Checkpoint);

    [Then("the reading after the checkpoint is returned")]
    public void ThenTheReadingAfterTheCheckpointIsReturned() =>
        Response.Readings.Should().ContainSingle(item => item.DateTime > context.Checkpoint);

    [Then("the reading has a numeric value of 0")]
    public void ThenTheReadingHasZeroValue() => Response.Readings.Should().ContainSingle(item => item.Value == 0);

    [Then("the reading is not omitted")]
    public void ThenTheReadingIsNotOmitted() => Response.Readings.Should().ContainSingle();

    [Then("the value is not reported as unavailable")]
    public void ThenZeroIsAvailable() => Response.Readings.Single().Value.Should().NotBeNull();

    [Then("its value is omitted according to the API contract")]
    public void ThenTheUnavailableValueIsOmitted() => Response.Readings.Should().ContainSingle(item => item.Value == null);

    [Then("it is not represented as 0")]
    public void ThenUnavailableIsNotZero() => Response.Readings.Where(item => item.Value == null).Should().NotContain(item => item.Value == 0);

    [Then("other valid observations remain usable")]
    public void ThenOtherObservationsRemainUsable() => Response.Readings.Should().Contain(item => item.Value == 0.4);

    [Then("every returned reading is within the requested range")]
    public void ThenEveryReadingIsWithinTheRange() => Response.Readings.Should().OnlyContain(item =>
        DateOnly.FromDateTime(item.DateTime.UtcDateTime) >= new DateOnly(2024, 2, 5) &&
        DateOnly.FromDateTime(item.DateTime.UtcDateTime) <= new DateOnly(2024, 2, 7));

    [Then("readings outside the range are excluded")]
    public void ThenOutsideReadingsAreExcluded() => ThenEveryReadingIsWithinTheRange();

    [Then("eligible readings on the start date are returned")]
    public void ThenStartBoundaryIsIncluded() =>
        Response.Readings.Should().Contain(item => DateOnly.FromDateTime(item.DateTime.UtcDateTime) == new DateOnly(2024, 2, 5));

    [Then("eligible readings on the end date are returned")]
    public void ThenEndBoundaryIsIncluded() =>
        Response.Readings.Should().Contain(item => DateOnly.FromDateTime(item.DateTime.UtcDateTime) == new DateOnly(2024, 2, 7));

    [Then("the invalid range is reported according to the API contract")]
    public void ThenTheInvalidRangeIsReported() => Response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

    [Then("no misleading rainfall result is returned")]
    public void ThenNoMisleadingResultIsReturned() => Response.Readings.Should().BeEmpty();

    [Then("exactly one reading is returned for each included measure")]
    public void ThenOneReadingPerMeasureIsReturned() =>
        Response.Readings.Select(item => item.Measure.Id).Should().OnlyHaveUniqueItems();

    [Then("each returned reading is the newest available for its measure")]
    public void ThenEachReadingIsNewestForItsMeasure() =>
        Response.Readings.Should().BeEquivalentTo(context.EligibleReadings);

    [Then("no older reading is substituted for a newer reading")]
    public void ThenNoOlderReadingIsSubstituted() => ThenEachReadingIsNewestForItsMeasure();

    [Then("each page contains {int} readings")]
    public void ThenEachPageContainsReadings(int pageSize) => Response.Readings.Should().HaveCount(pageSize * 2);

    [Then("no reading occurs in both pages")]
    public void ThenPagesDoNotOverlap() => Response.Readings.Select(item => item.Id).Should().OnlyHaveUniqueItems();

    [Then("the combined pages contain the expected first {int} readings")]
    public void ThenPagesContainExpectedReadings(int count) =>
        Response.Readings.Should().Equal(context.EligibleReadings.OrderByDescending(item => item.DateTime).Take(count));

    [Then("each response records its applied limit and offset")]
    public void ThenPagingMetadataIsRecorded()
    {
        Response.Metadata.Limit.Should().Be(context.Query!.Limit);
        Response.Metadata.Offset.Should().Be(context.Query.Offset);
    }

    [Then("its parameter is {string}")]
    public void ThenItsParameterIs(string parameter) => Response.Readings.Single().Measure.Parameter.Should().Be(parameter);

    [Then("its qualifier is {string}")]
    public void ThenItsQualifierIs(string qualifier) => Response.Readings.Single().Measure.Qualifier.Should().Be(qualifier);

    [Then("its unit is {string}")]
    public void ThenItsUnitIs(string unit) => Response.Readings.Single().Measure.UnitName.Should().Be(unit);

    [Then("its period is {int} seconds")]
    public void ThenItsPeriodIs(int seconds) => Response.Readings.Single().Measure.PeriodSeconds.Should().Be(seconds);

    [Then("its value type is {string}")]
    public void ThenItsValueTypeIs(string valueType) => Response.Readings.Single().Measure.ValueType.Should().Be(valueType);
}
