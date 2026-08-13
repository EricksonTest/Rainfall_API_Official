using NUnit.Framework;
using Rainfall_API.Models;
using Rainfall_API.Pages;

namespace Rainfall_API.Support;

public sealed class RainfallScenarioContext : IDisposable
{
    public string StationId { get; set; } = string.Empty;

    public DateOnly? RequestedStartDate { get; set; }

    public DateOnly? RequestedEndDate { get; set; }

    public RainfallMeasurementsPage MeasurementsPage { get; } = new();

    public ApiResult<RainfallReadingsResponse> Result =>
        MeasurementsPage.LastResult ?? throw new InvalidOperationException("No rainfall request has been made.");

    public RainfallReadingsResponse Response =>
        Result.Body ?? throw new AssertionException("The API response did not contain a JSON body.");

    public void Dispose() => MeasurementsPage.Dispose();
}
