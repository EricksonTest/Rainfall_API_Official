namespace Rainfall_API.Configuration;

public sealed record RainfallApiOptions(Uri BaseAddress)
{
    public static RainfallApiOptions EnvironmentAgency { get; } =
        new(new Uri("https://environment.data.gov.uk/flood-monitoring/"));
}
