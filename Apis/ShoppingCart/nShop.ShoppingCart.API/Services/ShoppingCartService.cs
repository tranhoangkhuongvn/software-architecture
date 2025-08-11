using AutoMapper;
using Grpc.Core;
using nShop.ShoppingCart.Repository;
using nShop.ShoppingCart.Repository.Dtos;

namespace nShop.ShoppingCart.API.Services;

internal class ShoppingCartService : API.ShoppingCartService.ShoppingCartServiceBase
{
    private readonly IShoppingCartRepository repository;
    private readonly IMapper mapper;
    private readonly ILogger<ShoppingCartService> logger;

    public ShoppingCartService(IShoppingCartRepository repository, IMapper mapper, ILogger<ShoppingCartService> logger)
    {
        this.repository = repository;
        this.mapper = mapper;
        this.logger = logger;
    }

    public override async Task<GrpcCreateOrUpdateCartReply> CreateOrUpdate(GrpcCreateOrUpdateCartRequest request, ServerCallContext context)
    {
        var cartModel = mapper.Map<CartModel>(request.Cart);

        var cart = await repository.CreateOrUpdateCartAsync(cartModel);

        if (cart == null)
            throw new RpcException(new Status(StatusCode.Internal, "Failed to create cart"));

        return new GrpcCreateOrUpdateCartReply()
        {
            Cart = mapper.Map<GrpcCart>(cart)
        };
    }

    public override async Task<GrpcGetCartResponse> GetCart(GrpcGetCartRequest request, ServerCallContext context)
    {
        var cart = await repository.GetCartAsync(Guid.Parse(request.CartId));
        if (cart == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Cart not found"));
        
        return new GrpcGetCartResponse()
        {
            Cart = mapper.Map<GrpcCart>(cart)
        };
    }
}
