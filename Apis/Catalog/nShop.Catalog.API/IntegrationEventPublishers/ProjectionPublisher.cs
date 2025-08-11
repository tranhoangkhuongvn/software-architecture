using nShop.Catalog.API.Helpers;

namespace nShop.Catalog.API.IntegrationEventPublishers
{
    public class ProjectionPublisher : INotificationHandler<DomainEventWrapper>
    {
        private readonly IProjectionBus projectionBus;
        private readonly ILogger<ProjectionPublisher> logger;

        public ProjectionPublisher(IProjectionBus projectionBus, ILogger<ProjectionPublisher> logger)
        {
            this.projectionBus = projectionBus ?? throw new ArgumentNullException(nameof(projectionBus));
            this.logger = logger;
        }

        public async Task Handle(DomainEventWrapper evtWrapper, CancellationToken cancellationToken)
        {
            if (evtWrapper.Event is ICatalogEvent catalogEvent)
            {
                await projectionBus.PublishAsync(catalogEvent, cancellationToken);
            }
        }
    }
}
