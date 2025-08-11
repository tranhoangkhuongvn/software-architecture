using EventStore.Client;
using Microsoft.Extensions.Configuration;
using nShop.Core;
using nShop.Core.SeedWork;
using System.Text.Json;

namespace nShop.Infrastructure.EventStore.EventStoreDB
{
    public class EventStoreDBRepository(EventStoreClient client,
        ISnapshotRepository? snapshotRepository = default,
        IStreamNameMapper? streamNameMapper = default, 
        IEventTypeNameMapper? eventTypeNameMapper = default) : IEventRepository
    {
        private readonly EventStoreClient client = client;
        private readonly ISnapshotRepository snapshotRepository = snapshotRepository ?? new NullSnapshotRepository();
        private readonly IStreamNameMapper streamNameMapper = streamNameMapper ?? DefaultStreamNameMapper.Instance;
        private readonly IEventTypeNameMapper eventTypeNameMapper = eventTypeNameMapper ?? DefaultEventTypeNameMapper.Instance;

        public EventStoreDBRepository(string connectionString, ISnapshotRepository? snapshotRepository, IConfiguration configuration, IStreamNameMapper? streamNameMapper = default, IEventTypeNameMapper? eventTypeNameMapper = default): 
            this(new EventStoreClient(GetSettings(connectionString, configuration)), snapshotRepository, streamNameMapper, eventTypeNameMapper)
        {
        }

        private static EventStoreClientSettings GetSettings(string connectionString, IConfiguration configuration)
        {
            var settings = EventStoreClientSettings.Create(connectionString);

            var section = configuration.GetSection("EventStore");
            if (section != null)
            {
                if (section["DefaultDeadline"] != null)
                {
                    settings.DefaultDeadline = TimeSpan.Parse(section["defaultDeadline"]!);
                }
            }

            return settings;
        }

        public async Task<ulong> AddAsync<T>(Guid id, T aggregate, CancellationToken cancellationToken = default) where T : class, IAggregate
        {
            var result = await client.AppendToStreamAsync(
                streamNameMapper.Map(id),
                StreamState.NoStream,
                aggregate.PendingEvents.Select(e => new EventData(
                    Uuid.NewUuid(),
                    eventTypeNameMapper.ToName(e.GetType()),
                    JsonSerializer.SerializeToUtf8Bytes(e, e.GetType())
                )),
                cancellationToken: cancellationToken
            );

            aggregate.Version = result.NextExpectedStreamRevision.ToUInt64();

            return aggregate.Version;
        }

        public Task<ulong> DeleteAsync<T>(Guid id, T aggregate, ulong? version = null, CancellationToken cancellationToken = default) where T : class, IAggregate
        {
            return UpdateAsync(id, aggregate, version, cancellationToken);
        }

        public async Task<T?> FindAsync<T>(Guid id, ulong? version = null, bool skipSnapshot = false,  CancellationToken cancellationToken = default) where T : class, IAggregate
        {
            if (!skipSnapshot)
            {
                var snapshot = await snapshotRepository.GetSnapshotAsync<T>(id, cancellationToken);
                if (snapshot != null)
                {
                    var readnonSnapshotEventResult = client.ReadStreamAsync(
                        Direction.Forwards,
                        streamNameMapper.Map(id),
                        snapshot.Version,
                        cancellationToken: cancellationToken
                    );

                    // if the snapshot is the last event, return the snapshot
                    // if the snapshot is not the last event, read the events from the snapshot version and apply the events to the snapshot

                    if (await readnonSnapshotEventResult.ReadState == ReadState.Ok)
                    {
                        var snapshotAggregate = snapshot.Value;

                        await readnonSnapshotEventResult.AggregateAsync(snapshotAggregate, (a, e) =>
                        {
                            if (snapshot.Version != e.Event.EventNumber.ToUInt64())
                            {
                                var eventData = CreateEvent(e);
                                if (eventData != null)
                                {
                                    a!.Project(eventData);
                                }

                                a!.Version = e.Event.EventNumber.ToUInt64();
                            }
                            return a;
                        }, cancellationToken: cancellationToken);

                        if (snapshotAggregate!.Version != snapshot.Version)
                        {
                            await snapshotRepository.AddSnapshotAsync(id, snapshotAggregate, snapshotAggregate.Version, cancellationToken);
                        }

                        return snapshotAggregate;
                    }
                }
            }

            var readResult = client.ReadStreamAsync(
                Direction.Forwards,
                streamNameMapper.Map(id),
                version ?? StreamPosition.Start,
                cancellationToken: cancellationToken
            );

            if (await readResult.ReadState == ReadState.StreamNotFound)
            {
                return null;
            }

            var aggregate = Activator.CreateInstance<T>();

            await readResult.AggregateAsync(aggregate, (a, e) => {
                var eventData = CreateEvent(e);
                if (eventData != null)
                {
                    a.Project(eventData);
                }

                a.Version = e.Event.EventNumber.ToUInt64();
                return a;
            }, cancellationToken: cancellationToken);

            //await foreach (var resolvedEvent in readResult)
            //{
            //    var eventData = CreateEvent(resolvedEvent);

            //    if (eventData is null)
            //    {
            //        continue;
            //    }
            //    aggregate.Project(eventData);
            //}

            await snapshotRepository.AddSnapshotAsync(id, aggregate, aggregate.Version, cancellationToken);

            return aggregate;
        }

        private object? CreateEvent(ResolvedEvent resolvedEvent)
        {
            var t = eventTypeNameMapper.ToType(resolvedEvent.Event.EventType);

            if (t is null)
            {
                return null;
            }

            return JsonSerializer.Deserialize(resolvedEvent.Event.Data.Span, t);
        }

        public async Task<ulong> UpdateAsync<T>(Guid id, T aggregate, ulong? version = null, CancellationToken cancellationToken = default) where T : class, IAggregate
        { 
            var events = aggregate.PendingEvents.Select(e => new EventData(
                Uuid.NewUuid(),
                eventTypeNameMapper.ToName(e.GetType()),
                JsonSerializer.SerializeToUtf8Bytes(e, e.GetType())
            ));

            var result = await client.AppendToStreamAsync(
                streamNameMapper.Map(id),
                version ?? aggregate.Version,
                events,
                cancellationToken: cancellationToken
            );

            return result.NextExpectedStreamRevision.ToUInt64();
        }
    }
}
