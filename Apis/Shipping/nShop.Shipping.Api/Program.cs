using Microsoft.EntityFrameworkCore;
using nShop.Shared;
using nShop.Shipping.Api.Infrastructure.Data;
using nShop.Shipping.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextPool<ShippingDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString(ServiceConnectionNames.PostgreSql), (dbbuilder) => {
        dbbuilder.ConfigureDataSource(ds => { 
            ds.ConnectionStringBuilder.Database = builder.Configuration["DatabaseName"] ?? "Shipping";
        });
    }));

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<ShippingService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
