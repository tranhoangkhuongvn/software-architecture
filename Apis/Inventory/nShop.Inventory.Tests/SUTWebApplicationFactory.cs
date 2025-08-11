using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using nShop.Inventory.Repository.MongDb;
using Testcontainers.MongoDb;
using MongoDB.Driver;

namespace nShop.Inventory.Tests;
public class SUTWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
{
    private MongoDbContainer? mongoDbContainer;

    public SUTWebApplicationFactory()
    {

    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.UseSetting("IsTest", "true");

        mongoDbContainer = new MongoDbBuilder().WithImage("mongo:8.0").WithUsername("admin").WithPassword("changeit").WithExposedPort(47019).Build();
        mongoDbContainer.StartAsync().Wait();

        //var config = new ConfigurationBuilder()
        //    .AddInMemoryCollection(new Dictionary<string, string?>
        //    {
        //        ["ConnectionStrings:MongoDb"] = $"mongodb://{mongoDbContainer.Hostname}:{mongoDbContainer.GetMappedPublicPort(27017)}"
        //    })
        //    .Build();

        //builder.UseConfiguration(
        //    config
        //);

        builder.ConfigureServices(services =>
        {
            services.Configure<MongoDbInventoryRepositoryOptions>(configureOptions => { });
            services.AddSingleton<IMongoClient>(new MongoClient(
                new MongoClientSettings
                {
                    Server = new MongoServerAddress(mongoDbContainer.Hostname, mongoDbContainer.GetMappedPublicPort(27017)),
                    Credential = MongoCredential.CreateCredential("admin", "admin", "changeit")
                }
                ));

            services.AddSingleton<IInventoryRepository, MongoDbInventoryRepository>();
            API.Bootstrapping.RegisterServicesExtension.RegisterServices(services);
        });

    }
}