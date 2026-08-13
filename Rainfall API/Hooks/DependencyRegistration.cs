using NUnit.Framework;
using Rainfall_API.Clients;
using Rainfall_API.Configuration;
using Rainfall_API.Context;
using Rainfall_API.Drivers;
using Rainfall_API.Support;
using Rainfall_API.Support.TestData;
using Reqnroll;
using Reqnroll.BoDi;

namespace Rainfall_API.Hooks;

[Binding]
public sealed class DependencyRegistration
{
    private readonly IObjectContainer container;

    public DependencyRegistration(IObjectContainer container) => this.container = container;

    [BeforeScenario("live_api", Order = -2000)]
    public void RequireLiveApiOptIn()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("RUN_LIVE_API"), "true", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Ignore("Set RUN_LIVE_API=true to run tests against the public Environment Agency service.");
        }
    }

    [BeforeScenario(Order = -1000)]
    public void RegisterScenarioDependencies(ScenarioContext scenario)
    {
        var context = new RainfallScenarioContext();
        container.RegisterInstanceAs(context);
        container.RegisterInstanceAs<IClock>(new SystemClock());

        IRainfallApiClient client;
        if (scenario.ScenarioInfo.CombinedTags.Contains("live_api"))
        {
            var httpClient = new HttpClient();
            container.RegisterInstanceAs(httpClient, dispose: true);
            client = new RainfallApiClient(httpClient, RainfallApiOptions.EnvironmentAgency);
        }
        else
        {
            var inMemoryClient = new InMemoryRainfallApiClient();
            container.RegisterInstanceAs<IRainfallTestData>(inMemoryClient);
            client = inMemoryClient;
        }

        container.RegisterInstanceAs<IRainfallApiClient>(client);
        container.RegisterInstanceAs<IRainfallDriver>(new RainfallDriver(client));
    }
}
