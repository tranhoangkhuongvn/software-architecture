using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using nShop.Core.IntegrationEvent;
using System.Text.Json;

namespace nShop.Infrastructure.EventBus.Kafka
{
    public class KafkaEventBus : IEventBus
    {
        private readonly string topic;
        private readonly IProducer<string, string> producer;
        private readonly ILogger<KafkaEventBus> logger;

        public KafkaEventBus(string topic, IProducer<string, string> producer, ILogger<KafkaEventBus> logger) { 
            this.topic = topic ?? throw new ArgumentNullException(nameof(topic));
            this.producer = producer;
            this.logger = logger;
        }

        public KafkaEventBus(string topic, IProducer<string, string> producer): this(topic, producer, NullLogger<KafkaEventBus>.Instance)
        { 
        }

        public Task PublishAsync(IIntegrationEvent @event, CancellationToken cancellationToken = default)
        {
            try
            {
                producer.Produce(topic, new Message<string, string> { Key = @event.GetType().FullName!, Value = JsonSerializer.Serialize(@event, @event.GetType()) });

                logger.LogInformation("Published event {@event}", @event);

                return Task.CompletedTask;
            } catch (Exception ex) {
                logger.LogError(ex, "Error publishing event {@event}", @event);

                return Task.FromException(ex);
            }
        }

        public Task PublishAsync(IEnumerable<IIntegrationEvent> events, CancellationToken cancellationToken = default)
        {
            try
            {
                foreach (var @event in events)
                {
                    producer.Produce(topic, new Message<string, string> { Key = @event.GetType().FullName!, Value = JsonSerializer.Serialize(@event, @event.GetType()) });

                    logger.LogInformation("Published event {@event}", @event);
                }

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error publishing events {@events}", events);

                return Task.FromException(ex);
            }
        }
    }
}
