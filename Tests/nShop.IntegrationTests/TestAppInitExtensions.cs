using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using nShop.Shared;

namespace nShop.IntegrationTests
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

            var resourceNotificationService = app.Services.GetRequiredService<ResourceNotificationService>();

            await resourceNotificationService.WaitForResourceAsync(ServiceConnectionNames.CatalogApi, KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);
            await resourceNotificationService.WaitForResourceAsync(ServiceConnectionNames.InventoryApi, KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);
            await resourceNotificationService.WaitForResourceAsync(ServiceConnectionNames.ShoppingCartApi, KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);
            await resourceNotificationService.WaitForResourceAsync("webshop-shop", KnownResourceStates.Running, cancellationToken).WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);

            return app;
        }
    }
}
