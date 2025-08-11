using nShop.Shared;
using nShop.ShoppingCart.API.Services;
using nShop.ShoppingCart.Repository.MongoDb;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.AddMongoDBClient(ServiceConnectionNames.MongoDb);
builder.Services.AddMongoDbShoppingCartRepository(options => {
    options.DatabaseName = builder.Configuration["ShoppingCart:DatabaseName"] ?? "Cart";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<ShoppingCartService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
