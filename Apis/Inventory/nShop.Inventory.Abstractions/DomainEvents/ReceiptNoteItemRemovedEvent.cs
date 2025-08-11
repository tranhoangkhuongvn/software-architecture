namespace nShop.Inventory.Abstractions.DomainEvents;

public class ReceiptNoteItemRemovedEvent : InventoryEvent
{
    public Guid Id { get; private set; }
    public Guid GoodsId { get; private set; }
    public string GoodsName { get; private set; }
    public long Quantity { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid TenantId { get; private set; }
    public ReceiptNoteItemRemovedEvent(Guid id, Guid goodsId, string goodsName, long quantity, Guid warehouseId, Guid tenantId)
    {
        Id = id;
        GoodsId = goodsId;
        GoodsName = goodsName;
        Quantity = quantity;
        WarehouseId = warehouseId;
        TenantId = tenantId;
    }
}
