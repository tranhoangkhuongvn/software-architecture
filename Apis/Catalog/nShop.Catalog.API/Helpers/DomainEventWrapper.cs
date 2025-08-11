namespace nShop.Catalog.API.Helpers
{
    public class DomainEventWrapper(IDomainEvent @event): INotification
    {
        public IDomainEvent Event { get; set; } = @event;
    }
}
