using AutoMapper;
using Grpc.Core;
using MediatR;
using nShop.Inventory.Abstractions.Entities;

namespace nShop.Inventory.API.Services;

internal class InventoryService : API.InventoryService.InventoryServiceBase
{
    private readonly IInventoryRepository inventoryRepository;
    private readonly IMediator mediator;
    private readonly IMapper mapper;
    private readonly ILogger<InventoryService> logger;

    public InventoryService(IInventoryRepository inventoryRepository,
        IMediator mediator,
        IMapper mapper,
        ILogger<InventoryService> logger)
    {
        this.inventoryRepository = inventoryRepository;
        this.mediator = mediator;
        this.mapper = mapper;
        this.logger = logger;
    }

    public override async Task<GrpcOpenWarehouseReply> OpenWarehouse(GrpcOpenWarehouseRequest request, ServerCallContext context)
    {
        var warehouse = mapper.Map<Warehouse>(request);
        warehouse.Id = Guid.CreateVersion7();

        logger.LogInformation("Open warehouse: {warehouse}", warehouse.Name);

        await inventoryRepository.OpenWarehouseAsync(warehouse);

        return new GrpcOpenWarehouseReply
        {
            Id = warehouse.Id.ToString()
        };
    }

    public override async Task<GrpcCreateReceiptNoteReply> CreateReceiptNote(GrpcCreateReceiptNoteRequest request, ServerCallContext context)
    {
        var createReceiptNoteRequest = mapper.Map<CreateReceiptNoteRequest>(request);

        logger.LogInformation("Create receipt note: {receiptNoteId}", createReceiptNoteRequest.Id);

        var result = await mediator.Send(createReceiptNoteRequest);

        if (result.IsSuccess)
        {
            if (result.Value == null)
                throw new RpcException(new Status(StatusCode.Internal, "Invalid state: result.Value == null"));

            return new GrpcCreateReceiptNoteReply();
        }
        else
        {
            throw new RpcException(new Status(StatusCode.Internal, result.Errors.Any() ? string.Join(',', result.Errors.Select(e => e.ErrorMessage)) : "Unknown error"));
        }
    }

    public override async Task<GrpcCreateDeliveryNoteReply> CreateDeliveryNote(GrpcCreateDeliveryNoteRequest request, ServerCallContext context)
    {
        var createDeliveryNoteRequest = mapper.Map<CreateDeliveryNoteRequest>(request);

        logger.LogInformation("Create delivery note: {deliveryNoteId}", createDeliveryNoteRequest.Id);


        var result = await mediator.Send(createDeliveryNoteRequest);

        if (result.IsSuccess)
        {
            if (result.Value == null)
                throw new RpcException(new Status(StatusCode.Internal, "Invalid state: result.Value == null"));

            return new GrpcCreateDeliveryNoteReply();
        }
        else
        {
            throw new RpcException(new Status(StatusCode.Internal, result.Errors.Any() ? string.Join(',', result.Errors.Select(e => e.ErrorMessage)) : "Unknown error"));
        }
    }

    public override async Task<GrpcGetGoodsQuantityReply> GetGoodsQuantity(GrpcGetGoodsQuantityRequest request, ServerCallContext context)
    {
        var getGoodsQuantityRequest = mapper.Map<GetGoodsQuantityRequest>(request);

        logger.LogInformation("Get goods quantity: {goodsIds}", string.Join(',', getGoodsQuantityRequest.GoodsIds));

        var result = await mediator.Send(getGoodsQuantityRequest);

        if (result.IsSuccess)
        {
            if (result.Value == null)
                throw new RpcException(new Status(StatusCode.Internal, "Invalid state: result.Value == null"));

            var r = new GrpcGetGoodsQuantityReply();
            foreach (var item in result.Value.GoodsQuantities)
            {
                r.GoodsQuantity.Add(
                    item.GoodsId.ToString(),
                    item.Quantity
                );
            }

            return r;
        }
        else
        {
            throw new RpcException(new Status(StatusCode.Internal, result.Errors.Any() ? string.Join(',', result.Errors.Select(e => e.ErrorMessage)) : "Unknown error"));
        }
    }
}
