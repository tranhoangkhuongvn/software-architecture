namespace nShop.ShoppingCart.Abstractions.Aggregates
{
    public class ShoppingCartItem
    {
        public Guid VariantId { get; set; }
        public string Title { get; set; } = string.Empty;
        public double Price { get; set; }
        public double DiscountPrice { get; set; }
        public int Quantity { get; set; }
        public string PictureUrl { get; set; } = string.Empty;
    }
}
