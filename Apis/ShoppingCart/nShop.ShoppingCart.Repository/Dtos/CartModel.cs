namespace nShop.ShoppingCart.Repository.Dtos
{
    public class CartModel
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public List<CartItemModel> Items { get; set; } = [];
    }
}
