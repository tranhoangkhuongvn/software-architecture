using Microsoft.Extensions.Logging;
using nShop.Core.IntegrationEvent;

namespace nShop.TestCore
{
    public class InMemoryEventBus : IEventBus
    {
        private readonly ILogger<InMemoryEventBus> logger;
        private readonly Queue<IIntegrationEvent> queue = [];

        public InMemoryEventBus(ILogger<InMemoryEventBus> logger)
        {
            this.logger = logger;
        }

        public Task PublishAsync(IIntegrationEvent @event, CancellationToken cancellationToken = default)
        {
            queue.Enqueue(@event);

            logger.LogInformation("Event published: {Event}", @event);

            return Task.CompletedTask;
        }

        public Task PublishAsync(IEnumerable<IIntegrationEvent> events, CancellationToken cancellationToken = default)
        {
            foreach (var @event in events)
                queue.Enqueue(@event);
            return Task.CompletedTask;
        }
    }
}
