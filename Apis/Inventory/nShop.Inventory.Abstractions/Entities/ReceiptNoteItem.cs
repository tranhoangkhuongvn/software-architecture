namespace nShop.Inventory.Abstractions.Entities;
public class ReceiptNoteItem
{
    public Guid Id { get; set; }
    public Guid ReceiptNoteId { get; set; }
    public Guid GoodsId { get; set; } // variant_id
    public string GoodsName { get; set; } = default!;
    public string Unit { get; set; } = default!;
    public long Quantity { get; set; }
    public long QuantityLeft { get; set; }
    public double UnitPrice { get; set; }
    public string Notes { get; set; } = default!;
}
