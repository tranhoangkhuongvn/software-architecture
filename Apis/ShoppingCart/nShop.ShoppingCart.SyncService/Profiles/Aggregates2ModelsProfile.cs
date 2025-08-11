using AutoMapper;
using nShop.ShoppingCart.Abstractions.Aggregates;
using nShop.ShoppingCart.Repository.Dtos;

namespace nShop.ShoppingCart.Repository.MongoDb.Profiles;

internal class Aggregates2ModelsProfile: Profile
{
    public Aggregates2ModelsProfile()
    {
        CreateMap<ShoppingCartItem, Dtos.CartItemModel>();
        CreateMap<Abstractions.Aggregates.ShoppingCart, CartModel>();
        CreateMap<CartItemModel, ShoppingCartItem>();
        CreateMap<CartModel, Abstractions.Aggregates.ShoppingCart>();
    }
}
