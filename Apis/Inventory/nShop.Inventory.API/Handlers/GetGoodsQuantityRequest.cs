namespace nShop.Inventory.API.Handlers;

public class GetGoodsQuantityHandler : IRequestHandler<GetGoodsQuantityRequest, Result<GetGoodsQuantityResponse>>
{
    private readonly IValidator<GetGoodsQuantityRequest> validator;
    private readonly IInventoryRepository repository;

    public GetGoodsQuantityHandler(IValidator<GetGoodsQuantityRequest> validator, IInventoryRepository repository)
    {
        this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<GetGoodsQuantityResponse>> Handle(GetGoodsQuantityRequest command, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<GetGoodsQuantityResponse>.Failure(validationResult.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)));
        }

        var result = await repository.GetGoodsQuantityAsync(command.GoodsIds, command.TenantId, command.WarehouseId, cancellationToken);

        return Result<GetGoodsQuantityResponse>.Success(new GetGoodsQuantityResponse {
            GoodsQuantities = result.Select(r => new GetGoodsQuantityResponse.GoodsQuantity
            {
                GoodsId = r.GoodsId,
                Quantity = r.Quantity
            })
        });
    }
}

public class GetGoodsQuantityRequest : IRequest<Result<GetGoodsQuantityResponse>>
{
    public IEnumerable<Guid> GoodsIds { get; set; } = [];
    public Guid TenantId { get; set; }
    public Guid? WarehouseId { get; set; }
}

public class GetGoodsQuantityResponse
{
    public IEnumerable<GoodsQuantity> GoodsQuantities { get; set; } = [];

    public class GoodsQuantity
    {
        public Guid GoodsId { get; set; }
        public long Quantity { get; set; }
    }
}
