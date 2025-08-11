namespace nShop.Catalog.DomainEvents
{
    public abstract class CategoryEvent : ICatalogEvent, INotification
    {
        public Guid CategoryId { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
