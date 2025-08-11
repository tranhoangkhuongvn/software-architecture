using AutoMapper;
using nShop.ShoppingCart.API;
using nShop.ShoppingCart.Repository.Dtos;

namespace nShop.ShoppingCart.Repository.MongoDb.Profiles;

internal class Grpc2ModelsProfile : Profile
{
    public Grpc2ModelsProfile()
    {
        CreateMap<GrpcCartItem, Dtos.CartItemModel>();
        CreateMap<GrpcCart, CartModel>();
        CreateMap<CartItemModel, GrpcCartItem>();
        CreateMap<CartModel, GrpcCart>();
    }
}
