namespace nShop.Catalog.API.Bootstrapping
{
    public static class SystemEventsExtensions
    {
        public async static Task PublishSystemStartedEventAsync(this IApplicationBuilder app, CancellationToken cancellationToken = default)
        {
            var eventBus = app.ApplicationServices.GetRequiredService<IEventBus>();
            await eventBus.PublishAsync(new SystemStartedIntegrationEvent(), cancellationToken);
        }
    }
}
