using Aspire.Hosting;

namespace nShop.Catalog.IntegrationTests;
public class TestClassFixture: IDisposable
{
    public TestClassFixture()
    {
        var appHostTask = DistributedApplicationTestingBuilder.CreateAsync<Projects.nShop_AppHost>();
        appHostTask.Wait();

        var appHost = appHostTask.Result;
        appHost.RegisterDefaults();
        // To output logs to the xUnit.net ITestOutputHelper, consider adding a package from https://www.nuget.org/packages?q=xunit+logging

        var appTask = appHost.BuildAsync();
        appTask.Wait();
        var app = appTask.Result;
        app.WaitForCatalogResourcesAsync().Wait();

        this.App = app;
    }

    public DistributedApplication App { get; }

    public void Dispose()
    {
    }
}
