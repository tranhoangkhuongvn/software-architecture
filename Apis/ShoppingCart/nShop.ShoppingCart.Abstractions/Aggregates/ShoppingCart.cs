namespace nShop.ShoppingCart.Abstractions.Aggregates
{
    public class ShoppingCart
    {
        public ShoppingCart() { }

        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public List<ShoppingCartItem> Items { get; set; } = [];

        public void AddItem(ShoppingCartItem item)
        {
            var existingItem = Items.FirstOrDefault(i => i.VariantId == item.VariantId);
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                Items.Add(item);
            }
        }

        public void RemoveItem(Guid variantId)
        {
            Items.RemoveAll(i => i.VariantId == variantId);
        }

        public void Clear()
        {
            Items.Clear();
        }

        public double TotalPrice => Items.Sum(i => i.Price * i.Quantity);
        public double TotalDiscountPrice => Items.Sum(i => i.DiscountPrice * i.Quantity);
        public int TotalQuantity => Items.Sum(i => i.Quantity);
    }
}
