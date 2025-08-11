using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace nShop.TestCore;
public static class TestModeLoggingExtensions
{
    public static void ConfigureTestModeLogging(this IHostApplicationBuilder builder)
    {
        if (builder.Configuration.GetValue<bool>("IsTest"))
        {
            builder.Logging.ClearProviders();
            builder.Logging.AddLog4Net();
            builder.Logging.SetMinimumLevel(LogLevel.Debug);
        }
    }
}
