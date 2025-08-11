using nShop.ShoppingCart.Repository.Dtos;

namespace nShop.ShoppingCart.Repository
{
    public interface IShoppingCartRepository
    {
        Task<CartModel> CreateOrUpdateCartAsync(CartModel cart);
        Task<CartModel?> GetCartAsync(Guid cartId);
        Task<CartModel> RemoveItemAsync(Guid cartId, Guid variantId);
        Task RemoveAllItemsAsync(Guid variantId);
        Task RemoveAllItemsAsync(Guid tenantId, Guid variantId);
        Task UpdateItemPriceAsync(Guid variantId, double price, double discountPrice);
        Task UpdateItemVariantNameAsync(Guid variantId, string name);
        Task UpdateItemProductNameAsync(Guid productId, string name);
    }
}
