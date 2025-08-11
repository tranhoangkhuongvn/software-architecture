using MongoDB.Driver;
using nShop.Inventory.Repository.MongDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testcontainers.MongoDb;

namespace nShop.Inventory.Tests
{
    public class ServiceFixture
    {
        private readonly MongoDbContainer mongoDbContainer = new MongoDbBuilder().WithImage("mongo:8.0").WithUsername("admin").WithPassword("changeit").WithReplicaSet().WithExposedPort(47019).Build();
        public IServiceProvider Services { get; private set; }

        public ServiceFixture() {
            mongoDbContainer.StartAsync().Wait();

            var services = new ServiceCollection();
            services.Configure<MongoDbInventoryRepositoryOptions>(configureOptions => { });
            services.AddSingleton<IMongoClient>(new MongoClient(
                new MongoClientSettings
                {
                    Server = new MongoServerAddress(mongoDbContainer.Hostname, mongoDbContainer.GetMappedPublicPort(27017)),
                    Credential = MongoCredential.CreateCredential("admin", "admin", "changeit")
                }
                ));

            services.AddLogging();
            services.AddTransient<IInventoryRepository, MongoDbInventoryRepository>();
            API.Bootstrapping.RegisterServicesExtension.RegisterServices(services);

            Services = services.BuildServiceProvider();
        }
    }
}
