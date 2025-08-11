using nShop.Aspire.EventStoreDB;
using nShop.Shared;
using nShop.AppHost.Bootstraping;

var builder = DistributedApplication.CreateBuilder(args);

if (builder.Configuration["ExternalServiceMode"] == "External")
{
    builder.AddExternalServices();
}
else
{
    builder.AddServiceDefaults();
}


await builder.Build().RunAsync();
