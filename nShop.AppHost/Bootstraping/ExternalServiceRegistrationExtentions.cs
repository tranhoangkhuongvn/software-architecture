using Aspire.Hosting;
using Microsoft.Extensions.Configuration;
using nShop.Aspire.EventStoreDB;
using nShop.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nShop.AppHost.Bootstraping
{
    internal static class ExternalServiceRegistrationExtentions
    {
        private const string ConnectionStringEnvironmentName = "ConnectionStrings";

        public static IDistributedApplicationBuilder AddExternalServices(this IDistributedApplicationBuilder builder)
        {
            return AddServices(builder, true);
        }

        public static IDistributedApplicationBuilder AddServiceDefaults(this IDistributedApplicationBuilder builder)
        {
            return AddServices(builder, false);
        }

        private static IDistributedApplicationBuilder AddServices(IDistributedApplicationBuilder builder, bool useExternalServices)
        {
            if (useExternalServices)
            {
                List<KeyValuePair<string, string?>> externalConnectionStrings = [];

                var mongoConnection = BuildUrlWithAuthentication(builder.Configuration.GetConnectionString(ServiceConnectionNames.MongoDb), "root", Environment.GetEnvironmentVariable("MONGO_INITDB_ROOT_PASSWORD"));
                externalConnectionStrings.Add(new KeyValuePair<string, string?>(ServiceConnectionNames.MongoDb, mongoConnection));

                var elasticConnection = BuildUrlWithAuthentication(ServiceConnectionNames.Elasticsearch, "elastic", Environment.GetEnvironmentVariable("ELASTIC_PASSWORD"));
                externalConnectionStrings.Add(new KeyValuePair<string, string?>(ServiceConnectionNames.Elasticsearch, elasticConnection));

                //builder.Configuration.AddInMemoryCollection(externalConnectionStrings);

                builder.Configuration[$"{ConnectionStringEnvironmentName}:{ServiceConnectionNames.MongoDb}"] = mongoConnection;
                builder.Configuration[$"{ConnectionStringEnvironmentName}:{ServiceConnectionNames.Elasticsearch}"] = elasticConnection;
            }

            var cache = useExternalServices ? builder.AddConnectionString(ServiceConnectionNames.Redis) : builder.AddRedis(ServiceConnectionNames.Redis).WithRedisInsight();
            var eventsnapshot = useExternalServices ? builder.AddConnectionString(ServiceConnectionNames.EventSnapshot) : builder.AddRedis(ServiceConnectionNames.EventSnapshot).WithRedisInsight();
            var eventstore = useExternalServices ? builder.AddConnectionString(ServiceConnectionNames.EventStore) : builder.AddEventStore(ServiceConnectionNames.EventStore)
                .WithDataVolume()
                .WithLogsVolume();
            var kafka = useExternalServices ? builder.AddConnectionString(ServiceConnectionNames.EventBus) : builder.AddKafka(ServiceConnectionNames.EventBus).WithKafkaUI();
            var mongoDb = useExternalServices ? builder.AddConnectionString(ServiceConnectionNames.MongoDb) : builder.AddMongoDB(ServiceConnectionNames.MongoDb).WithMongoExpress().WithDataVolume(); // here we use MongoDB for both read/write model, but we can use different databases using replicas
            var elasticsearch = useExternalServices ? builder.AddConnectionString(ServiceConnectionNames.Elasticsearch) : builder.AddElasticsearch(ServiceConnectionNames.Elasticsearch).WithDataVolume().WithContainerRuntimeArgs("--memory=512m");
            var postgresql = useExternalServices ? builder.AddConnectionString(ServiceConnectionNames.PostgreSql) : builder.AddPostgres(ServiceConnectionNames.PostgreSql).WithPgAdmin().WithDataVolume();

            var catalogSyncService = builder.AddProject<Projects.nShop_Catalog_SyncService>(ServiceConnectionNames.CatalogSyncService)
                .WithEnvironment("SyncHandlerType", "MongoDb")
                .WithExternalServiceMode(useExternalServices)
                .WithReference(mongoDb)
                .WithReference(cache)
                .WithReference(kafka)
                .WithReference(elasticsearch);

            var shoppingCartSyncService = builder.AddProject<Projects.nShop_ShoppingCart_SyncService>(ServiceConnectionNames.ShoppingCartSyncService)
                .WithExternalServiceMode(useExternalServices)
                .WithReference(mongoDb)
                .WithReference(cache)
                .WithReference(kafka);
            if (!useExternalServices)
            {
                shoppingCartSyncService = shoppingCartSyncService
                    .WaitFor(mongoDb)
                    .WaitFor(cache)
                    .WaitFor(kafka);
            }

            var catalogApi = builder.AddProject<Projects.nShop_Catalog_API>(ServiceConnectionNames.CatalogApi)
                .WithExternalServiceMode(useExternalServices)
                .WithReference(cache)
                .WithReference(kafka)
                .WithReference(mongoDb)
                .WithReference(eventstore)
                .WithReference(eventsnapshot)
                .WithReference(elasticsearch);
            if (!useExternalServices)
            {
                catalogApi = catalogApi
                    .WaitFor(kafka)
                    .WaitFor(mongoDb)
                    .WaitFor(eventstore)
                    .WaitFor(eventsnapshot)
                    .WaitFor(catalogSyncService);
            }

            var shoppingCartApi = builder.AddProject<Projects.nShop_ShoppingCart_API>(ServiceConnectionNames.ShoppingCartApi)
                .WithExternalServiceMode(useExternalServices)
                .WithReference(cache)
                .WithReference(kafka)
                .WithReference(mongoDb);
            if (!useExternalServices)
            {
                shoppingCartApi = shoppingCartApi.WaitFor(mongoDb).WaitFor(cache).WaitFor(kafka);
            }

            var inventoryApi = builder.AddProject<Projects.nShop_Inventory_API>(ServiceConnectionNames.InventoryApi)
                .WithExternalServiceMode(useExternalServices)
                .WithReference(cache)
                .WithReference(kafka)
                .WithReference(mongoDb)
                .WithReference(eventstore)
                .WithReference(eventsnapshot);
            if (!useExternalServices)
            {
                inventoryApi = inventoryApi
                    .WaitFor(kafka)
                    .WaitFor(mongoDb)
                    .WaitFor(eventstore)
                    .WaitFor(eventsnapshot);
            }
            var shippingApi = builder.AddProject<Projects.nShop_Shipping_Api>(ServiceConnectionNames.ShippingApi)
                .WithExternalServiceMode(useExternalServices)
                .WithReference(postgresql);
            if (!useExternalServices)
            {
                shippingApi = inventoryApi
                    .WaitFor(postgresql);
            }

            builder.AddProject<Projects.nShop_Web>(ServiceConnectionNames.UiWeb)
                .WithExternalServiceMode(useExternalServices)
                .WithExternalHttpEndpoints()
                .WithReference(catalogApi)
                .WithReference(cache)
                .WaitFor(catalogApi);

            return builder;
        }

        private static string BuildUrlWithAuthentication(string? uriString, string? user, string? pasword)
        {
            ArgumentNullException.ThrowIfNull(uriString, nameof(uriString));

            var uriBuilder = new UriBuilder(uriString)
            {
                UserName = user,
                Password = pasword
            };

            return uriBuilder.ToString();
        }

        public static IResourceBuilder<T> WithConnectionString<T>(this IResourceBuilder<T> builder, string name, string? value) where T : IResourceWithEnvironment
        {
            return builder.WithEnvironment($"{ConnectionStringEnvironmentName}__{name}", value);
        }

        public static IResourceBuilder<T> WithExternalServiceMode<T>(this IResourceBuilder<T> builder, bool isExternal) where T : IResourceWithEnvironment
        {
            return builder.WithEnvironment("IsExternalServiceMode", isExternal.ToString());
        }
    }
}