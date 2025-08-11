namespace nShop.Catalog.API.IntegrationEventPublishers
{
    public class CategoryDomainEventNotificationHandler : INotificationHandler<CategoryEvent>
    {
        private readonly IEventBus eventBus;
        private readonly IMapper mapper;

        public CategoryDomainEventNotificationHandler(IEventBus eventBus, IMapper mapper)
        {
            this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task Handle(CategoryEvent notification, CancellationToken cancellationToken)
        {
            switch (notification) {
                case CategoryCreatedEvent evt:
                    await eventBus.PublishAsync(mapper.Map<CategoryCreatedEvent, CategoryCreatedIntegrationEvent>(evt), cancellationToken);
                    break;
                case CategoryUpdatedEvent evt:
                    await eventBus.PublishAsync(mapper.Map<CategoryUpdatedEvent, CategoryUpdatedIntegrationEvent>(evt), cancellationToken);
                    break;
            }
        }
    }
}
