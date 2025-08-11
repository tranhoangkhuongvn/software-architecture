
namespace nShop.Catalog.Aggregates;
public class Collection : IAggregate, ITenancyEntity
{
    public Guid Id { get; set; }
    public Guid CollectionId => Id;
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public ulong Version { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public IEnumerable<IDomainEvent> PendingEvents => throw new NotImplementedException();

    public void Project(object @event)
    {
        throw new NotImplementedException();
    }

    public void ResetEvents()
    {
        throw new NotImplementedException();
    }
}
