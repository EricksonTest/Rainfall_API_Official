using Rainfall_API.Domain;

namespace Rainfall_API.Context;

public sealed class RainfallScenarioContext
{
    public RainfallStation? Station { get; set; }
    public RainfallStation? OtherStation { get; set; }
    public RainfallQuery? Query { get; set; }
    public RainfallResponse? Response { get; set; }
    public DateTimeOffset? Checkpoint { get; set; }
    public IReadOnlyList<RainfallReading> EligibleReadings { get; set; } = [];

    public RainfallStation SelectedStation =>
        Station ?? throw new InvalidOperationException("No rainfall station has been selected.");

    public RainfallResponse LastResponse =>
        Response ?? throw new InvalidOperationException("No rainfall request has been made.");
}
