namespace nShop.Inventory.API.Handlers;

public class CreateDeliveryNoteHandler : IRequestHandler<CreateDeliveryNoteRequest, Result<CreateDeliveryNoteResponse>>
{
    private readonly IValidator<CreateDeliveryNoteRequest> validator;
    private readonly IMediator mediator;
    private readonly IInventoryRepository repository;
    private readonly IEventBus eventBus;

    public CreateDeliveryNoteHandler(IValidator<CreateDeliveryNoteRequest> validator, IInventoryRepository repository, IMediator mediator, IEventBus eventBus)
    {
        this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
        this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
    }

    public async Task<Result<CreateDeliveryNoteResponse>> Handle(CreateDeliveryNoteRequest command, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<CreateDeliveryNoteResponse>.Failure(validationResult.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)));
        }

        var id = Guid.CreateVersion7();

        foreach (var item in command.Items)
        {
            if (item.Id == Guid.Empty)
                item.Id = Guid.CreateVersion7();

            var requiredQuantity = item.Quantity;
            var result = await repository.TryFindAvailableReceiptNoteItemsAsync(item.GoodsId, command.WarehouseId, requiredQuantity, cancellationToken);
            if (result.IsSuccess)
            {

            }
            else
            {
                return Result<CreateDeliveryNoteResponse>.Failure(new ValidationError("GoodsId", "Not enough goods in stock"));
            }
        }

        //await repository.AddReceiptNoteAsync(command, cancellationToken);

        //foreach (var item in command.Items)
        //{
        //    var evt = new ReceiptNoteItemAddedEvent(id, item.GoodsId, item.GoodsName, item.Quantity, item.Price);
        //    await mediator.Publish(evt, cancellationToken);
        //}

        //foreach (var item in command.Items)
        //{
        //    try
        //    {
        //        var evt = new GoodsAddedIntegrationEvent()
        //        {
        //            GoodsId = item.GoodsId,
        //            Quantity = item.Quantity,
        //            WarehouseId = command.WarehouseId
        //        };
        //        await eventBus.PublishAsync(evt, cancellationToken);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result<CreateDeliveryNoteResponse>.Failure(new ValidationError("EventBus", ex.Message));
        //    }
        //}

        return Result<CreateDeliveryNoteResponse>.Success(new CreateDeliveryNoteResponse { Id = id });
    }
}

public class CreateDeliveryNoteRequest : DeliveryNote, IRequest<Result<CreateDeliveryNoteResponse>>
{
    public PickupPolicies PickupPolicy { get; set; } = PickupPolicies.Auto;
}

public enum PickupPolicies
{
    Auto
}

public class CreateDeliveryNoteResponse
{
    public Guid Id { get; set; }
}
