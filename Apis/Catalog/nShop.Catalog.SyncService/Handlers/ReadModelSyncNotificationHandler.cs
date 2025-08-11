using nShop.Catalog.SyncService.Abstractions;

namespace nShop.Catalog.SyncService.Handlers
{
    internal class ReadModelSyncNotificationHandler : INotificationHandler<EventNotification>
    {
        private readonly IReadModelSyncFactory readModelSyncFactory;
        private readonly ILogger<ReadModelSyncNotificationHandler> logger;

        public ReadModelSyncNotificationHandler(IReadModelSyncFactory readModelSyncFactory, ILogger<ReadModelSyncNotificationHandler> logger)
        {
            this.readModelSyncFactory = readModelSyncFactory;
            this.logger = logger;
        }

        public Task Handle(EventNotification notification, CancellationToken cancellationToken)
        {
            try
            {
                if (notification.Event is ICatalogEvent catalogEvent)
                {
                    var readModelSync = readModelSyncFactory.GetSyncEventHandler();
                    return readModelSync.HandleAsync(catalogEvent);
                }

                logger.LogWarning("Unsupported event type: {eventType}", notification.Event.GetType().Name);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error handling event {@event}", notification.Event);
                throw;
            }
        }
    }
}
