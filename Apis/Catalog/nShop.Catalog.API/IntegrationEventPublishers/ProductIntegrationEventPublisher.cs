using nShop.Catalog.API.Helpers;

namespace nShop.Catalog.API.IntegrationEventPublishers
{
    public class ProductDomainEventNotificationHandler : 
        INotificationHandler<DomainEventWrapper>
    {
        private readonly IEventBus eventBus;
        private readonly IMapper mapper;
        private readonly ILogger<ProductDomainEventNotificationHandler> logger;

        public ProductDomainEventNotificationHandler(IEventBus eventBus, IMapper mapper, ILogger<ProductDomainEventNotificationHandler> logger)
        {
            this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            this.logger = logger;
        }

        public async Task Handle(DomainEventWrapper dew, CancellationToken cancellationToken)
        {
            switch (dew.Event)
            {
                case ProductUpdatedEvent evt:
                    await eventBus.PublishAsync(mapper.Map<ProductUpdatedEvent, ProductUpdatedIntegrationEvent>(evt), cancellationToken);
                    break;
                case ProductCreatedEvent evt:
                    await eventBus.PublishAsync(mapper.Map<ProductCreatedEvent, ProductCreatedIntegrationEvent>(evt), cancellationToken);
                    break;
                case ProductPublishedEvent evt:
                    await eventBus.PublishAsync(mapper.Map<ProductPublishedEvent, ProductPublishedIntegrationEvent>(evt), cancellationToken);
                    break;
                case ProductUnpublishedEvent evt:
                    await eventBus.PublishAsync(mapper.Map<ProductUnpublishedEvent, ProductUnpublishedIntegrationEvent>(evt), cancellationToken);
                    break;
                case VariantPriceChangedEvent evt:
                    await eventBus.PublishAsync(mapper.Map<VariantPriceChangedIntegrationEvent>(evt), cancellationToken);
                    break;
                case VariantUpdatedEvent evt:
                    await eventBus.PublishAsync(mapper.Map<VariantUpdatedIntegrationEvent>(evt), cancellationToken);
                    break;
            }
        }
    }
}
