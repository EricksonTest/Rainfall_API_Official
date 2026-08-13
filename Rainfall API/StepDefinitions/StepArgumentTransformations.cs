using System.Globalization;
using Reqnroll;

namespace Rainfall_API.StepDefinitions;

[Binding]
public sealed class StepArgumentTransformations
{
    [StepArgumentTransformation(@"^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z)$")]
    public DateTimeOffset ToUtcTimestamp(string value) =>
        DateTimeOffset.ParseExact(value, "yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
}
