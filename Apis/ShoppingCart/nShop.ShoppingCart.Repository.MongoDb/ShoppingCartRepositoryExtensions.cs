using Microsoft.Extensions.DependencyInjection;

namespace nShop.ShoppingCart.Repository.MongoDb;
public static class ShoppingCartRepositoryExtensions
{
    public static IServiceCollection AddMongoDbShoppingCartRepository(this IServiceCollection services, Action<MongoDbShoppingCartRepositoryOptions>? configureOptions = null)
    {
        var options = new MongoDbShoppingCartRepositoryOptions();
        configureOptions?.Invoke(options);

        services.AddSingleton(options);
        services.AddSingleton<IShoppingCartRepository, MongoDbShoppingCartRepository>();
        return services;
    }
}
