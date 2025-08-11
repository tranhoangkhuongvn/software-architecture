namespace nShop.Inventory.API.DomainEventHandlers;
public class ReceiptNoteItemAddedEventHandler: INotificationHandler<ReceiptNoteItemAddedEvent>
{
    private readonly IInventoryRepository inventoryRepository;
    private readonly ILogger<ReceiptNoteItemAddedEventHandler> logger;

    public ReceiptNoteItemAddedEventHandler(IInventoryRepository inventoryRepository, ILogger<ReceiptNoteItemAddedEventHandler> logger)
    {
        this.inventoryRepository = inventoryRepository;
        this.logger = logger;
    }

    public async Task Handle(ReceiptNoteItemAddedEvent request, CancellationToken cancellationToken)
    {
        logger.LogInformation("CategoryPublishedEventHandler - Handle - ReceiptNoteItemAddedEvent");

        await inventoryRepository.AddGoodsQuantityAsync(request.GoodsId, request.Quantity, request.WarehouseId, request.TenantId, cancellationToken);
    }
}