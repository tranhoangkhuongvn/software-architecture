using nShop.Core.SeedWork;
using System.Text.Json;

namespace nShop.TestCore;
public class InMemoryEventRepository : IEventRepository
{
    private readonly Dictionary<Guid, List<InMemoryEvent>> _eventStore;

    public InMemoryEventRepository()
    {
        _eventStore = [];
    }

    public Task<T?> FindAsync<T>(Guid id, ulong? version = null, bool skipSnapshot = false, CancellationToken cancellationToken = default) where T : class, IAggregate
    {
        if (_eventStore.TryGetValue(id, out var events))
        {
            var aggregate = Activator.CreateInstance<T>();

            foreach (var resolvedEvent in events)
            {
                var eventData = InMemoryEventRepository.CreateEvent(resolvedEvent);

                if (eventData is null)
                {
                    continue;
                }
                aggregate.Project(eventData);
            }

            return Task.FromResult<T?>(aggregate);
        }

        return Task.FromResult<T?>(null);
    }

    private static object? CreateEvent(InMemoryEvent resolvedEvent)
    {
        var t = Type.GetType(resolvedEvent.EventType);

        if (t is null)
        {
            return null;
        }

        return JsonSerializer.Deserialize(resolvedEvent.Data, t);
    }

    public Task<ulong> AddAsync<T>(Guid id, T aggregate, CancellationToken cancellationToken = default) where T : class, IAggregate
    {
        return UpdateAsync(id, aggregate, cancellationToken: cancellationToken);
    }

    public Task<ulong> UpdateAsync<T>(Guid id, T aggregate, ulong? expectedRevision = null, CancellationToken cancellationToken = default) where T : class, IAggregate
    {
        var events = aggregate.PendingEvents.Select(e => new InMemoryEvent(
            Guid.CreateVersion7(),
            e.GetType().AssemblyQualifiedName!,
            JsonSerializer.SerializeToUtf8Bytes(e, e.GetType())
        ));

        if (_eventStore.TryGetValue(id, out var existingEvents))
        {
            if (expectedRevision.HasValue && expectedRevision.Value != (ulong)existingEvents.Count)
            {
                throw new Exception("Concurrency conflict");
            }

            existingEvents.AddRange(events);
            return Task.FromResult((ulong)existingEvents.Count());
        }
        else
        {
            _eventStore.Add(id, events.ToList());
            return Task.FromResult((ulong)events.Count());
        }
    }

    public Task<ulong> DeleteAsync<T>(Guid id, T aggregate, ulong? expectedRevision = null, CancellationToken cancellationToken = default) where T : class, IAggregate
    {
        return UpdateAsync(id, aggregate, expectedRevision, cancellationToken);
    }

    internal class InMemoryEvent(Guid id, string eventType, byte[] data)
    {
        public Guid Id { get; set; } = id;
        public string EventType { get; set; } = eventType ?? throw new ArgumentNullException(nameof(eventType));
        public byte[] Data { get; set; } = data ?? throw new ArgumentNullException(nameof(data));
    }
}
