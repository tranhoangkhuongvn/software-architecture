using Microsoft.Extensions.DependencyInjection;
using nShop.Catalog.API;
namespace nShop.Catalog.Client;
public static class CatalogClientRegistrationExtensions
{
    public static IServiceCollection RegisterCatalogClient(this IServiceCollection services, string url) {

        services.AddGrpcClient<CatalogService.CatalogServiceClient>(o =>
        {
            o.Address = new Uri(url);
        }).AddServiceDiscovery();

        return services;
    }

    public static IServiceCollection RegisterCatalogClient(this IServiceCollection services)
    {
        return services.RegisterCatalogClient("http://catalog-api");
    }
}
