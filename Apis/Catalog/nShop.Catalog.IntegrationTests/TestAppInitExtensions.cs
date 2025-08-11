using Aspire.Hosting;

namespace nShop.Catalog.IntegrationTests
{
    internal static class TestAppInitExtensions
    {
        public static void RegisterDefaults(this IDistributedApplicationTestingBuilder appHost)
        {
            appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
            {
                clientBuilder.AddStandardResilienceHandler();
            });
        }

        public static async Task<DistributedApplication> WaitForCatalogResourcesAsync(this DistributedApplication app, CancellationToken cancellationToken = default)
        {
            if (cancellationToken == default)
            {
                cancellationToken = CancellationToken.None;
            }

            //var resourceNotificationService = app.Services.GetRequiredService<ResourceNotificationService>();
            await app.StartAsync(cancellationToken);

            //await resourceNotificationService.WaitForResourceAsync("cache", KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(60), cancellationToken);
            //await resourceNotificationService.WaitForResourceAsync("event-bus", KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(60), cancellationToken);
            //await resourceNotificationService.WaitForResourceAsync("catalog-mongo-db", KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(60), cancellationToken);
            //await resourceNotificationService.WaitForResourceAsync("catalog-api", KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(60), cancellationToken);
            //await resourceNotificationService.WaitForResourceAsync("catalog-sync-service", KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(60), cancellationToken);

            return app;
        }
    }
}
