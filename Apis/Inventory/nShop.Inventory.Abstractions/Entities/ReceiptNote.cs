namespace nShop.Inventory.Abstractions.Entities;

public class ReceiptNoteBase
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public ReceiptNoteStates State { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid SupplierId { get; set; }
    public string ReferenceCode { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public string Notes { get; set; } = default!;
    public string Contract { get; set; } = default!;
    public string DeliveryPerson { get; set; } = default!;
}
public class ReceiptNote: ReceiptNoteBase
{
    public List<ReceiptNoteItem> Items { get; set; } = [];
}
public enum ReceiptNoteStates
{
    Draft,
    Received,
    Canceled
}

