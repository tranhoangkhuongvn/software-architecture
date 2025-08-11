namespace nShop.Inventory.Abstractions.Entities;
public class DeliveryNoteItem
{
    public Guid Id { get; set; }
    public Guid DeliveryNoteId { get; set; }
    public Guid GoodsId { get; set; } // variant_id
    public string GoodsName { get; set; } = default!;
    public string Unit { get; set; } = default!;
    public long Quantity { get; set; }
    public Guid ReceiptNoteItemId { get; set; }
}
