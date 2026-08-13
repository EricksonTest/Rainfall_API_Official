namespace Rainfall_API.Domain;

public sealed record RainfallMeasure(
    string Id,
    string StationReference,
    string Parameter,
    string Qualifier,
    string UnitName,
    int PeriodSeconds,
    string ValueType);
