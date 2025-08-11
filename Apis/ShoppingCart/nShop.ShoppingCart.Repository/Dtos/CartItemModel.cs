namespace nShop.ShoppingCart.Repository.Dtos
{
    public class CartItemModel
    {
        public Guid VariantId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string VariantName { get; set; } = string.Empty;
        public double Price { get; set; }
        public double DiscountPrice { get; set; }
        public int Quantity { get; set; }
        public string PictureUrl { get; set; } = string.Empty;
    }
}
