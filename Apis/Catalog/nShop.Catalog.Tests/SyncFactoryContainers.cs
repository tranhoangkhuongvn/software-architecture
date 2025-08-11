using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Driver;
using nShop.Catalog.SyncService.Abstractions;
using nShop.Catalog.SyncService.MongoDb;
using Testcontainers.MongoDb;

namespace nShop.Catalog.Tests
{
    public class SyncFactoryContainers
    {
        private const string LocalConnectionString = "mongodb://localhost:47017";
        public MongoDbContainer? MongoDbContainer { get; }
        public IReadModelSyncFactory SyncFactory { get; }

        private bool useLocalMongoDb = false;

        public SyncFactoryContainers()
        {
            if (useLocalMongoDb) 
            {
                this.SyncFactory = new MongoDbReadModelSyncFactory(new MongoClient(LocalConnectionString), NullLoggerFactory.Instance);
            }
            else
            {
                this.MongoDbContainer = new MongoDbBuilder()
                    .WithExposedPort(47017)
                    .WithImage("mongo:8.0")
                    .Build();
                this.MongoDbContainer.StartAsync().Wait();
                this.SyncFactory = new MongoDbReadModelSyncFactory(new MongoClient(MongoDbContainer.GetConnectionString()), NullLoggerFactory.Instance);
            }
        }
    }
}