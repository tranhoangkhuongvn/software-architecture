using Elastic.Clients.Elasticsearch;
using nShop.Catalog.Elasticsearch;
using nShop.Core;
using nShop.Infrastructure.EventSnapshot.Redis;
using nShop.Shared;
using StackExchange.Redis;

namespace nShop.Catalog.API.Bootstrapping
{
    public static class RegisterServicesExtension
    {
        public static void RegisterServices(this WebApplicationBuilder builder)
        {
            builder.ConfigureTestModeLogging();

            builder.Services.AddSingleton<IStreamNameMapper>(new DefaultStreamNameMapper("catalog"));

            builder.AddKeyedRedisClient(ServiceConnectionNames.EventSnapshot);
            builder.Services.AddTransient<ISnapshotRepository>(
                sp => new RedisSnapshotRepository(
                    sp.GetRequiredKeyedService<IConnectionMultiplexer>(ServiceConnectionNames.EventSnapshot),
                    sp.GetRequiredService<IStreamNameMapper>()
                    )
                );

            builder.AddRedisDistributedCache(ServiceConnectionNames.Redis);

            builder.Services.RegisterServices();
            builder.RegisterEventBus();
            builder.RegisterSyncFactory();
            builder.RegisterElasticSearch(ServiceConnectionNames.Elasticsearch);

            builder.Services.AddTransient<IEventRepository>(services => new EventStoreDBRepository(
                builder.Configuration.GetConnectionString(ServiceConnectionNames.EventStore) ?? throw new InvalidOperationException("EventStoreDB connection string is missing."),
                services.GetService<ISnapshotRepository>(),
                builder.Configuration,
                services.GetRequiredService<IStreamNameMapper>()
            ));
        }

        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddGrpc();
            services.AddAutoMapper(typeof(Program).Assembly);
            services.AddMediatR(cfg =>
            {
                cfg.RegisterGenericHandlers = true;

                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(Product).Assembly);
            });

            services.AddValidatorsFromAssemblyContaining<Program>();
            services.AddValidatorsFromAssemblyContaining<Product>();
        }

        public static void RegisterEventBus(this WebApplicationBuilder builder)
        {
            builder.AddKafkaProducer<string, string>(ServiceConnectionNames.EventBus);
            builder.Services.AddKafkaEventBus(ServiceConnectionNames.CatalogEventBusTopic);
            builder.Services.AddKafkaProjectionBus(ServiceConnectionNames.CatalogProjectionBus);
        }

        public static void RegisterSyncFactory(this WebApplicationBuilder builder)
        {
            var handlerType = builder.Configuration["SyncHandlerType"];
            if ("MongoDb".Equals(handlerType, StringComparison.OrdinalIgnoreCase))
            {
                builder.AddMongoDBClient(ServiceConnectionNames.MongoDb);
                builder.Services.AddScoped<IReadModelSyncFactory, MongoDbReadModelSyncFactory>();

                builder.Services.AddScoped<IReadModelSyncDataReader<ProductDto>>(
                    sp => new CachedReadModelSyncDataReader<ProductDto>(sp.GetRequiredService<IReadModelSyncFactory>().GetReader<ProductDto>(),
                    sp.GetRequiredService<IDistributedCache>(),
                    sp.GetRequiredService<ILogger<CachedReadModelSyncDataReader<ProductDto>>>()));

                builder.Services.AddScoped<IReadModelSyncDataReader<CategoryDto>>(
                    sp => new CachedReadModelSyncDataReader<CategoryDto>(sp.GetRequiredService<IReadModelSyncFactory>().GetReader<CategoryDto>(),
                    sp.GetRequiredService<IDistributedCache>(),
                    sp.GetRequiredService<ILogger<CachedReadModelSyncDataReader<CategoryDto>>>()
            ));
            }
            else
            {
                throw new NotSupportedException($"Handler type {handlerType} is not supported.");
            }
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
                builder.Services.AddTransient(services => new ElasticsearchClient(
                    new Uri(builder.Configuration.GetConnectionString(connectionName) ?? throw new Exception($"Connection string '{connectionName}' not found"))
                ));
            }

            return builder;
        }
    }
}
