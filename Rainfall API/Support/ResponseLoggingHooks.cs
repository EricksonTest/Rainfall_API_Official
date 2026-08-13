using System.Text.Json;
using NUnit.Framework;

namespace Rainfall_API.Support;

[Binding]
public sealed class ResponseLoggingHooks
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly RainfallScenarioContext context;

    public ResponseLoggingHooks(RainfallScenarioContext context) => this.context = context;

    [AfterScenario]
    public void LogApiResponse()
    {
        var result = context.MeasurementsPage.LastResult;

        TestContext.Out.WriteLine($"API response for: {TestContext.CurrentContext.Test.Name}");

        if (result is null)
        {
            TestContext.Out.WriteLine("No deserialized API response was available.");
            return;
        }

        TestContext.Out.WriteLine($"Status: {(int)result.StatusCode} {result.StatusCode}");
        TestContext.Out.WriteLine(JsonSerializer.Serialize(result.Body, JsonOptions));
    }
}
