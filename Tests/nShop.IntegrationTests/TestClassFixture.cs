using Aspire.Hosting;

namespace nShop.IntegrationTests;
public class TestClassFixture : IDisposable
{
    public TestClassFixture()
    {
        var appHostTask = DistributedApplicationTestingBuilder.CreateAsync<Projects.nShop_AppHost>();
        appHostTask.Wait();

        var appHost = appHostTask.Result;
        appHost.RegisterDefaults();

        var appTask = appHost.BuildAsync();
        appTask.Wait();
        var app = appTask.Result;
        app.WaitForCatalogResourcesAsync().Wait();

        App = app;
    }

    public DistributedApplication App { get; }

    public void Dispose()
    {
    }
}
