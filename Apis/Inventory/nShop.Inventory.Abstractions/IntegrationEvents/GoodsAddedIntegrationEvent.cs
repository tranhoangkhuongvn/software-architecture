using nShop.Core.IntegrationEvent;

namespace nShop.Inventory.Abstractions.IntegrationEvents
{
    public class GoodsAddedIntegrationEvent: IntegrationEvent
    {
        public Guid GoodsId { get; set; }
        public long Quantity { get; set; }
        public Guid WarehouseId { get; set; }
    }
}
