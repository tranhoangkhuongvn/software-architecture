namespace nShop.Inventory.Abstractions.Entities;
public class DeliveryNote
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public DeliveryNoteStates State { get; set; }
    public Guid WarehouseId { get; set; }
    public string ReferenceCode { get; set; } = default!;
    public DateTime DeliveryDate { get; set; }
    public string DeliveryPerson { get; set; } = default!;
    public string Notes { get; set; } = default!;
    public Guid? OrderId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public List<DeliveryNoteItem> Items { get; set; } = [];
}

public enum DeliveryNoteStates
{
    Draft,
    Delivered,
    Canceled
}
