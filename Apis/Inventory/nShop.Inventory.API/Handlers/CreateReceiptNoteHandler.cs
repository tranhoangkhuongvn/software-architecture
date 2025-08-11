namespace nShop.Inventory.API.Handlers;

public class CreateReceiptNoteHandler : IRequestHandler<CreateReceiptNoteRequest, Result<CreateReceiptNoteResponse>>
{
    private readonly IValidator<CreateReceiptNoteRequest> validator;
    private readonly IMediator mediator;
    private readonly IInventoryRepository repository;
    private readonly IEventBus eventBus;

    public CreateReceiptNoteHandler(IValidator<CreateReceiptNoteRequest> validator, IInventoryRepository repository, IMediator mediator, IEventBus eventBus)
    {
        this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
        this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
    }

    public async Task<Result<CreateReceiptNoteResponse>> Handle(CreateReceiptNoteRequest command, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<CreateReceiptNoteResponse>.Failure(validationResult.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)));
        }

        var id = Guid.CreateVersion7();

        await repository.AddReceiptNoteAsync(command, cancellationToken);

        foreach (var item in command.Items)
        {
            var evt = new ReceiptNoteItemAddedEvent(id, item.GoodsId, item.GoodsName, item.Quantity, command.WarehouseId, command.TenantId);
            await mediator.Publish(evt, cancellationToken);
        }

        foreach (var item in command.Items)
        {
            try
            {
                var evt = new GoodsAddedIntegrationEvent()
                {
                    GoodsId = item.GoodsId,
                    Quantity = item.Quantity,
                    WarehouseId = command.WarehouseId
                };
                await eventBus.PublishAsync(evt, cancellationToken);
            }
            catch (Exception ex)
            {
                return Result<CreateReceiptNoteResponse>.Failure(new ValidationError("EventBus", ex.Message));
            }
        }

        return Result<CreateReceiptNoteResponse>.Success(new CreateReceiptNoteResponse { Id = id });
    }
}

public class CreateReceiptNoteRequest : ReceiptNote, IRequest<Result<CreateReceiptNoteResponse>>
{
}

public class CreateReceiptNoteResponse
{
    public Guid Id { get; set; }
}
