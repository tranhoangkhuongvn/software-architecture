using Aspire.Hosting;
using nShop.Shared;

namespace nShop.IntegrationTests;

public partial class IntegrationTest : IClassFixture<TestClassFixture>, IAsyncLifetime
{
    private readonly TestClassFixture _fixture;

    public IntegrationTest(TestClassFixture fixture)
    {
        _fixture = fixture;
    }

    public DistributedApplication App => _fixture.App;

    public Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}
