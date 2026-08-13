namespace Rainfall_API.Domain;

public sealed record RainfallReading(
    string Id,
    DateTimeOffset DateTime,
    RainfallMeasure Measure,
    double? Value);
