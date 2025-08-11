using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using nShop.ShoppingCart.Repository.Dtos;

namespace nShop.ShoppingCart.Repository.MongoDb;
public class MongoDbShoppingCartRepository : IShoppingCartRepository
{
    private readonly IMongoClient mongoDbClient;
    private readonly string databaseName;
    private readonly ILogger<MongoDbShoppingCartRepository> logger;
    private readonly IMongoCollection<CartModel> cartCollection;

    static MongoDbShoppingCartRepository()
    {
#pragma warning disable CS0618
        BsonDefaults.GuidRepresentation = GuidRepresentation.Standard;
        BsonDefaults.GuidRepresentationMode = GuidRepresentationMode.V3;
#pragma warning restore CS0618

        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        var objectDiscriminatorConvention = BsonSerializer.LookupDiscriminatorConvention(typeof(object));
        var objectSerializer = new ObjectSerializer(objectDiscriminatorConvention, GuidRepresentation.Standard);
        BsonSerializer.RegisterSerializer(objectSerializer);
    }

    public MongoDbShoppingCartRepository(IMongoClient mongoDbClient, MongoDbShoppingCartRepositoryOptions options, ILogger<MongoDbShoppingCartRepository> logger)
    {
        this.mongoDbClient = mongoDbClient;
        this.databaseName = options.DatabaseName;
        this.logger = logger;

        this.cartCollection = mongoDbClient.GetDatabase(databaseName).GetCollection<CartModel>(nameof(CartModel));
    }

    public async Task<CartModel> CreateOrUpdateCartAsync(CartModel cart)
    {
        try
        {
            logger.LogInformation("Create cart: {id}", cart.Id);
            await cartCollection.InsertOneAsync(cart);

            return cart;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while creating cart");
            throw;
        }
    }

    public async Task<CartModel?> GetCartAsync(Guid cartId)
    {
        try
        {
            var cart = await (await cartCollection.FindAsync(c => c.Id == cartId)).SingleOrDefaultAsync();

            return cart;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while finding cart");
            throw;
        }
    }

    public Task<CartModel> RemoveItemAsync(Guid cartId, Guid variantId)
    {
        throw new NotImplementedException();
    }

    public async Task RemoveAllItemsAsync(Guid variantId)
    {
        try
        {
            logger.LogInformation("Removing variant '{id}' from all carts", variantId);

            var filter = Builders<CartModel>.Filter.ElemMatch(x => x.Items, Builders<CartItemModel>.Filter.Eq(x => x.VariantId, variantId));

            var update = Builders<CartModel>.Update
                .PullFilter(x => x.Items, Builders<CartItemModel>.Filter.Eq(x => x.VariantId, variantId));

            var result = await cartCollection.UpdateManyAsync(filter, update);

            logger.LogInformation("Removed variant '{id}' from {count} carts", variantId, result.ModifiedCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while removing variant from carts");
        }
    }
    public async Task RemoveAllItemsAsync(Guid tenantId, Guid variantId)
    {
        try
        {
            logger.LogInformation("Removing variant '{id}' from all carts", variantId);

            var filter = Builders<CartModel>.Filter.Eq(x => x.TenantId, tenantId)
                & Builders<CartModel>.Filter.ElemMatch(x => x.Items, Builders<CartItemModel>.Filter.Eq(x => x.VariantId, variantId));

            var update = Builders<CartModel>.Update
                .PullFilter(x => x.Items, Builders<CartItemModel>.Filter.Eq(x => x.VariantId, variantId));

            var result = await cartCollection.UpdateManyAsync(filter, update);

            logger.LogInformation("Removed variant '{id}' from {count} carts", variantId, result.ModifiedCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while removing variant from carts");
        }
    }

    public async Task UpdateItemPriceAsync(Guid variantId, double price, double discountPrice)
    {
        try
        {
            logger.LogInformation("Update item price '{id}' to: {p}, discount price: {dp}", variantId, price, discountPrice);

            var filter = Builders<CartModel>.Filter.ElemMatch(x => x.Items, Builders<CartItemModel>.Filter.Eq(x => x.VariantId, variantId));

            var update = Builders<CartModel>.Update
                .Set(x => x.Items.FirstMatchingElement().Price, price)
                .Set(x => x.Items.FirstMatchingElement().DiscountPrice, discountPrice);

            await cartCollection.UpdateManyAsync(filter, update);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating item price");
        }
    }

    public async Task UpdateItemVariantNameAsync(Guid variantId, string name)
    {
        try
        {
            logger.LogInformation("Update item variant name '{id}' to: {n}", variantId, name);

            var filter = Builders<CartModel>.Filter.ElemMatch(x => x.Items, Builders<CartItemModel>.Filter.Eq(x => x.VariantId, variantId));

            var update = Builders<CartModel>.Update
                .Set(x => x.Items.FirstMatchingElement().VariantName, name);

            await cartCollection.UpdateManyAsync(filter, update);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating item variant name");
        }
    }

    public async Task UpdateItemProductNameAsync(Guid productId, string name)
    {
        try
        {
            logger.LogInformation("Update product name '{id}' to: {n}", productId, name);

            var filter = Builders<CartModel>.Filter.ElemMatch(x => x.Items, Builders<CartItemModel>.Filter.Eq(x => x.ProductId, productId));

            var update = Builders<CartModel>.Update
                .Set(x => x.Items.FirstMatchingElement().ProductName, name);

            await cartCollection.UpdateManyAsync(filter, update);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating item product name");
        }
    }
}
