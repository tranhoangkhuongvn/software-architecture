using Grpc.Net.Client.Configuration;

namespace nShop.Catalog.IntegrationTests
{
    internal class DefaultGrpcOptions
    {
        public static MethodConfig GetMethodConfig()
        {
            return new MethodConfig
            {
                Names = { MethodName.Default },
                RetryPolicy = new RetryPolicy
                {
                    MaxAttempts = 5,
                    InitialBackoff = TimeSpan.FromSeconds(1),
                    MaxBackoff = TimeSpan.FromSeconds(10),
                    BackoffMultiplier = 2,
                    RetryableStatusCodes = { Grpc.Core.StatusCode.Unavailable }
                }
            };
        }
    }
}
