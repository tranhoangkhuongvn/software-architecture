using nShop.ShoppingCart.Abstractions.Aggregates;

namespace nShop.ShoppingCart.Abstractions.IntegrationEvents
{
    public class ShoppingCartCreatedEvent
    {
        public Guid CartId { get; set; }
        public Dictionary<Guid, ShoppingCartItem> Items { get; set; } = [];
    }
}
