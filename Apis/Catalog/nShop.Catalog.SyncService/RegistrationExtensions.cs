using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using nShop.Catalog.Elasticsearch;
using nShop.Catalog.SyncService.Abstractions;
using nShop.Catalog.SyncService.MongoDb;
using nShop.Shared;

namespace nShop.Catalog.SyncService;
internal static class RegistrationExtensions
{
    public static IHostApplicationBuilder RegisterSyncFactory(this IHostApplicationBuilder builder, string connectionName)
    {
        var handlerType = builder.Configuration["SyncHandlerType"];
        if ("MongoDb".Equals(handlerType, StringComparison.OrdinalIgnoreCase))
        {
            builder.AddMongoDBClient(connectionName);
            builder.Services.AddTransient<IReadModelSyncFactory, MongoDbReadModelSyncFactory>();
        }
        else
        {
            throw new NotSupportedException($"Handler type {handlerType} is not supported.");
        }

        return builder;
    }
    public static IHostApplicationBuilder RegisterElasticSearch(this IHostApplicationBuilder builder, string connectionName)
    {
        if (builder.Configuration["IsExternalServiceMode"] == "false")
        {
            builder.AddElasticsearchClient(connectionName: connectionName,
                configureClientSettings: (settings) =>
                {
                    settings.DefaultMappingFor<ProductIndexDocument>(m => m.IndexName(nameof(ProductIndexDocument).ToLower()));
                }
            );
        }
        else
        {
            var settings = new ElasticsearchClientSettings(new Uri(builder.Configuration.GetConnectionString(connectionName) ?? throw new Exception($"Connection string '{connectionName}' not found")));
            settings.DefaultMappingFor<ProductIndexDocument>(m => m.IndexName(nameof(ProductIndexDocument).ToLower()));

            builder.Services.AddTransient(services => new ElasticsearchClient(
                settings
            ));
        }

        return builder;
    }
}
