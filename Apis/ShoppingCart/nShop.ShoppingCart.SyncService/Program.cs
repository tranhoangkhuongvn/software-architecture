using nShop.Shared;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddLogging(configure => configure.AddConsole());
builder.Services.UseKafkaPullServiceWorker(options => 
{
    options.ServiceName = "nShop.ShoppingCart.SyncService";
    options.BootstrapServers = builder.Configuration.GetConnectionString(ServiceConnectionNames.EventBus) ?? throw new ArgumentNullException(ServiceConnectionNames.EventBus);
    options.GroupId = builder.Configuration["Kafka:GroupId"] ?? throw new ArgumentNullException("Kafka:GroupId");
    options.Topic = builder.Configuration["Kafka:Topic"] ?? throw new ArgumentNullException("Kafka:Topic");
    options.LoadEventType = (t) =>
    {
        return typeof(SystemStartedIntegrationEvent).Assembly.GetType(t);
    };
});

builder.AddMongoDBClient(ServiceConnectionNames.MongoDb);
builder.Services.AddMongoDbShoppingCartRepository(options => { 
    options.DatabaseName = builder.Configuration["ShoppingCart:DatabaseName"] ?? "Cart";
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(ShoppingCartNotificationHandler).Assembly);
});
builder.Services.AddAutoMapper(typeof(ShoppingCartNotificationHandler).Assembly);

var host = builder.Build();
host.Run();
