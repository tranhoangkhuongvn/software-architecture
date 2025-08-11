using Grpc.Core;
using nShop.Shipping.Api;

namespace nShop.Shipping.Api.Services;

internal class ShippingService : Api.ShippingService.ShippingServiceBase
{
    private readonly ILogger<ShippingService> _logger;
    public ShippingService(ILogger<ShippingService> logger)
    {
        _logger = logger;
    }
}
