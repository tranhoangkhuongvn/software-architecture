using nShop.Catalog.Client;
using nShop.Shared;

namespace nShop.Web.Bootstraping;

public static class ServiceRegistrationExtensions
{
    public static IServiceCollection RegisterClients(this IServiceCollection services)
    {
        return services.RegisterCatalogClient(ServiceConnectionNames.CatalogApi);
    }
}
