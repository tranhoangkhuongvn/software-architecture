using nShop.Inventory.Abstractions.Entities;

namespace nShop.Inventory.Repository
{
    public interface IInventoryRepository
    {
        Task AddReceiptNoteAsync(ReceiptNote note, CancellationToken cancellationToken = default);
        Task<ReceiptNote?> FindReceiptNoteAsync(Guid id, Guid tenantId, CancellationToken cancellationToken = default);
        Task<WarehouseArea> FindWarehouseAreaAsync(Guid id, Guid warehouseId, CancellationToken cancellationToken = default);
        Task<WarehouseArea> FindWarehouseAreaAsync(Guid warehouseId, CancellationToken cancellationToken = default);
        Task<Warehouse?> FindWarehouseAsync(Guid id, Guid tenantId, CancellationToken cancellationToken = default);
        Task OpenWarehouseAreaAsync(WarehouseArea area, CancellationToken cancellationToken = default);
        Task<bool> OpenWarehouseAsync(Warehouse warehouse, CancellationToken cancellationToken = default);
        Task<FindAvailableReceiptNoteItemsResult> TryFindAvailableReceiptNoteItemsAsync(Guid goodsId, Guid warehouseId, long requiredQuantity, CancellationToken cancellationToken);
        Task<IEnumerable<GoodsQuantity>> GetGoodsQuantityAsync(IEnumerable<Guid> goodsIds, Guid tenantId, Guid? warehouseId, CancellationToken cancellationToken = default);
        Task AddGoodsQuantityAsync(Guid goodsId, long quantity, Guid warehouseId, Guid tenantId, CancellationToken cancellationToken);
        Task<TryCreateDeliveryNoteResult> TryCreateDeliveryNoteItemsAsync(Guid warehouseId, IEnumerable<DeliveryNoteItem> items, CancellationToken cancellationToken);
    }

    public class FindAvailableReceiptNoteItemsResult
    {
        public bool IsSuccess { get; init; }
        public required IEnumerable<FindAvailableReceiptNoteItem> Items { get; init; }

        public static FindAvailableReceiptNoteItemsResult Success(IEnumerable<FindAvailableReceiptNoteItem> items)
        {
            return new FindAvailableReceiptNoteItemsResult
            {
                IsSuccess = true,
                Items = items
            };
        }

        public static FindAvailableReceiptNoteItemsResult Fail()
        {
            return new FindAvailableReceiptNoteItemsResult
            {
                IsSuccess = false,
                Items = []
            };
        }
    }

    public class FindAvailableReceiptNoteItem
    {
        public Guid ReceiptNoteId { get; init; }
        public Guid ReceiptNoteItemId { get; init; }
        public long Quantity { get; init; }
    }

    public class DeliveryNoteRequestItem
    {
        public Guid GoodsId { get; set; } // variant_id
        public long Quantity { get; set; }
    }

    public class TryCreateDeliveryNoteItemsResult
    {
        public Guid ReceiptNoteId { get; init; }
        public Guid ReceiptNoteItemId { get; init; }
        public long Quantity { get; init; }
    }

    public class TryCreateDeliveryNoteResult
    {
        public bool IsSuccess { get; init; }
        public IEnumerable<TryCreateDeliveryNoteItemsResult> Items { get; init; } = [];
        public static TryCreateDeliveryNoteResult Success(IEnumerable<TryCreateDeliveryNoteItemsResult> items)
        {
            return new TryCreateDeliveryNoteResult
            {
                IsSuccess = true,
                Items = items
            };
        }
        public static TryCreateDeliveryNoteResult Fail()
        {
            return new TryCreateDeliveryNoteResult
            {
                IsSuccess = false,
                Items = []
            };
        }
    }

    public class GoodsQuantity 
    {
        public Guid GoodsId { get; init; }
        public long Quantity { get; init; }
    }
}
