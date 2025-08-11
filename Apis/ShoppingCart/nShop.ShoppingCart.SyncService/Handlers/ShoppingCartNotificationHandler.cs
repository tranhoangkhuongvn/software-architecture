using MediatR;
using nShop.ShoppingCart.Repository;

namespace nShop.ShoppingCart.SyncService.Handlers;
public class ShoppingCartNotificationHandler : INotificationHandler<EventNotification>
{
    private readonly IShoppingCartRepository _repository;
    private readonly ILogger<ShoppingCartNotificationHandler> _logger;
    public ShoppingCartNotificationHandler(IShoppingCartRepository repository, ILogger<ShoppingCartNotificationHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task Handle(EventNotification notification, CancellationToken cancellationToken)
    {
        if (notification.Event is VariantPublishedIntegrationEvent variantPublishedIntegrationEvent)
        {
            _logger.LogInformation("Handling event {@event}", variantPublishedIntegrationEvent);

            await _repository.RemoveAllItemsAsync(variantPublishedIntegrationEvent.VariantId);
        }
        else if (notification.Event is VariantUnpublishedIntegrationEvent variantUnpublishedIntegrationEvent)
        {
            _logger.LogInformation("Handling event {@event}", variantUnpublishedIntegrationEvent);

            await _repository.RemoveAllItemsAsync(variantUnpublishedIntegrationEvent.VariantId);
        }
        else if (notification.Event is VariantPriceChangedIntegrationEvent variantPriceChangedIntegrationEvent)
        {
            _logger.LogInformation("Handling event {@event}", variantPriceChangedIntegrationEvent);

            await _repository.UpdateItemPriceAsync(variantPriceChangedIntegrationEvent.VariantId, variantPriceChangedIntegrationEvent.Price, variantPriceChangedIntegrationEvent.DiscountPrice);
        }
        else if (notification.Event is VariantUpdatedIntegrationEvent variantUpdatedIntegrationEvent)
        {
            _logger.LogInformation("Handling event {@event}", variantUpdatedIntegrationEvent);

            await _repository.UpdateItemVariantNameAsync(variantUpdatedIntegrationEvent.VariantId, variantUpdatedIntegrationEvent.Name);
        }
        else if (notification.Event is ProductUpdatedIntegrationEvent productUpdatedIntegrationEvent)
        {
            _logger.LogInformation("Handling event {@event}", productUpdatedIntegrationEvent);

            await _repository.UpdateItemProductNameAsync(productUpdatedIntegrationEvent.ProductId, productUpdatedIntegrationEvent.Name);
        }
        else
        {
            _logger.LogInformation("Unhandled event {@event}", notification.Event);
        }
    }
}
