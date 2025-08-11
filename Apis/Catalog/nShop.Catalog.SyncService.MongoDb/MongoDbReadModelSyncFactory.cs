using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;

namespace nShop.Catalog.SyncService.MongoDb
{
    public class MongoDbReadModelSyncFactory : IReadModelSyncFactory
    {
        private readonly IMongoClient mongoDbClient;
        private readonly ILoggerFactory loggerFactory;
        private readonly IMapper mapper;
        private readonly string database;

        static MongoDbReadModelSyncFactory()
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

        public MongoDbReadModelSyncFactory(IMongoClient mongoDbClient, ILoggerFactory loggerFactory, Action<MongoDbReadModelSyncFactoryConfig>? configAction = null)
        {
            var config = new MongoDbReadModelSyncFactoryConfig();
            configAction?.Invoke(config);

            this.mongoDbClient = mongoDbClient;
            this.database = config.Database;
            this.loggerFactory = loggerFactory;

            var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<CatalogEvent2DtoProfile>());
            mapper = mapperConfig.CreateMapper();
        }

        public IReadModelSyncDataReader<T> GetReader<T>() where T : class, IDto
        {
            //if (typeof(T) == typeof(ProductDto))
            //{
            //    return (IReadModelSyncDataReader<T>)new MongoDbProductDtoDataReader(mongoDbClient, loggerFactory.CreateLogger<MongoDbReadModelSyncDataReader<ProductDto>>());
            //}

            return new MongoDbReadModelSyncDataReader<T>(mongoDbClient, database, loggerFactory.CreateLogger<MongoDbReadModelSyncDataReader<T>>());
        }

        public IReadModelSyncEventHandler GetSyncEventHandler()
        {
            return new MongoDbReadModelSyncEventHandler(mongoDbClient, database, mapper, loggerFactory.CreateLogger<MongoDbReadModelSyncEventHandler>());
        }
    }

    public class MongoDbReadModelSyncFactoryConfig
    {
        public string Database { get; set; } = "Catalog";
    }
}
