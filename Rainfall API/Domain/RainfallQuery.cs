namespace Rainfall_API.Domain;

public sealed record RainfallQuery
{
    public int? Limit { get; init; }
    public int? Offset { get; init; }
    public bool SortDescending { get; init; }
    public bool Latest { get; init; }
    public DateOnly? Date { get; init; }
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public DateTimeOffset? Since { get; init; }
}
