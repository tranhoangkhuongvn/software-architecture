namespace nShop.ShoppingCart.Abstractions.IntegrationEvents
{
    public class ItemAddedEvent
    {
        public int CartId { get; set; }
        public Guid VariantId { get; set; }
        public Guid ProductId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
