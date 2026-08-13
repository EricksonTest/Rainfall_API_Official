namespace Rainfall_API.Support;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
