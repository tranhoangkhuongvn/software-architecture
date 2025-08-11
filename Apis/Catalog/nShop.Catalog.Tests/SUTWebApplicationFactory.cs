using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using nShop.Core.SeedWork;
using nShop.Infrastructure.EventStore.EventStoreDB;
using nShop.Shared;
using Testcontainers.Elasticsearch;
using Testcontainers.EventStoreDb;
using Testcontainers.Kafka;
using Testcontainers.MongoDb;
using Testcontainers.Redis;

namespace nShop.Catalog.Tests;
public class SUTWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
{
    private EventStoreDbContainer? eventStoreDbContainer;
    private MongoDbContainer? mongoDbContainer;
    private KafkaContainer? kafkaContainer;
    private RedisContainer? redisContainer;
    private readonly ElasticsearchContainer elasticsearchContainer = new ElasticsearchBuilder().Build();

    public SUTWebApplicationFactory()
    {

    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.UseSetting("IsTest", "true");

        //logger.LogInformation("Loading EventStoreDb...");

        eventStoreDbContainer = new EventStoreDbBuilder()
            .WithImage("eventstore/eventstore:23.10.1-jammy")
            .WithEnvironment("EVENTSTORE_ENABLE_ATOM_PUB_OVER_HTTP", "true")
            .WithExposedPort(42113)
            .Build();
        eventStoreDbContainer.StartAsync().Wait();

        mongoDbContainer = new MongoDbBuilder().WithImage("mongo:8.0").WithExposedPort(47018).Build();
        mongoDbContainer.StartAsync().Wait();

        kafkaContainer = new KafkaBuilder().WithImage("confluentinc/cp-kafka:latest-ubi8").WithExposedPort(49092).Build();
        kafkaContainer.StartAsync().Wait();

        redisContainer = new RedisBuilder().WithExposedPort(46379).Build();
        redisContainer.StartAsync().Wait();

        elasticsearchContainer.StartAsync().Wait();

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"ConnectionStrings:{ServiceConnectionNames.EventStore}"] = $"esdb://admin:changeit@{eventStoreDbContainer.Hostname}:{eventStoreDbContainer.GetMappedPublicPort(2113)}?tls=false&tlsVerifyCert=false",
                [$"ConnectionStrings:{ServiceConnectionNames.EventBus}"] = $"{kafkaContainer.Hostname}:{kafkaContainer.GetMappedPublicPort(9092)}",
                [$"ConnectionStrings:{ServiceConnectionNames.EventSnapshot}"] = $"{redisContainer.Hostname}:{redisContainer.GetMappedPublicPort(6379)}",
                [$"ConnectionStrings:{ServiceConnectionNames.Redis}"] = $"{redisContainer.Hostname}:{redisContainer.GetMappedPublicPort(6379)}",
                [$"ConnectionStrings:{ServiceConnectionNames.MongoDb}"] = $"mongodb://{mongoDbContainer.Hostname}:{mongoDbContainer.GetMappedPublicPort(27017)}",
                [$"ConnectionStrings:{ServiceConnectionNames.Elasticsearch}"] = elasticsearchContainer.GetConnectionString(),
                ["SyncHandlerType"] = "MongoDb"
            })
            .Build();


        builder.UseConfiguration(
            config
        );

        builder.ConfigureServices(services =>
        {
            services.AddSingleton<IEventRepository>(new EventStoreDBRepository(
                config.GetConnectionString(ServiceConnectionNames.EventStore)!, null, config
                ));
            API.Bootstrapping.RegisterServicesExtension.RegisterServices(services);
        });

    }
}