using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;

namespace nShop.Inventory.API.Bootstrapping;
public static class RegisterServicesExtension
{
    public static void RegisterServices(this WebApplicationBuilder builder)
    {
        builder.AddRedisDistributedCache(ServiceConnectionNames.Redis);
        builder.Services.RegisterServices();
        builder.RegisterEventBus();
        builder.RegisterRepository();
    }

    public static void RegisterServices(this IServiceCollection services)
    {
        services.AddGrpc();
        services.AddAutoMapper(typeof(Program).Assembly);
        services.AddMediatR(cfg =>
        {
            cfg.RegisterGenericHandlers = true;

            cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
        });

        services.AddValidatorsFromAssemblyContaining<Program>();
    }

    public static void RegisterEventBus(this WebApplicationBuilder builder)
    {
        builder.AddKafkaProducer<string, string>(ServiceConnectionNames.EventBus);
        builder.Services.AddKafkaEventBus(ServiceConnectionNames.InventoryEventBusTopic);
    }
    public static void RegisterRepository(this WebApplicationBuilder builder)
    {
#pragma warning disable CS0618
        BsonDefaults.GuidRepresentation = GuidRepresentation.Standard;
        BsonDefaults.GuidRepresentationMode = GuidRepresentationMode.V3;
#pragma warning restore CS0618

        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        var objectDiscriminatorConvention = BsonSerializer.LookupDiscriminatorConvention(typeof(object));
        var objectSerializer = new ObjectSerializer(objectDiscriminatorConvention, GuidRepresentation.Standard);
        BsonSerializer.RegisterSerializer(objectSerializer);
        
        builder.AddMongoDBClient(ServiceConnectionNames.MongoDb);
        builder.Services.Configure<MongoDbInventoryRepositoryOptions>(builder.Configuration.GetSection("MongoDb"));
        builder.Services.AddTransient<IInventoryRepository, MongoDbInventoryRepository>();
    }
}
