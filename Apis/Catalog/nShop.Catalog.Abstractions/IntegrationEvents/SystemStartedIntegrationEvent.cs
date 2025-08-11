using nShop.Core.IntegrationEvent;

namespace nShop.Catalog.IntegrationEvents
{
    public class SystemStartedIntegrationEvent : IIntegrationEvent
    {
        public Guid EventId { get; } = Guid.CreateVersion7();
        public DateTime StartTime { get; } = DateTime.UtcNow;
        public string SystemName { get; private set; } = "Catalog";

        public SystemStartedIntegrationEvent()
        {
        }
        public SystemStartedIntegrationEvent(string systemName)
        {
            SystemName = systemName;
        }
    }
}