namespace nShop.Inventory.Abstractions.Entities;
public class Warehouse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = default!;
    public Address Address { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool IsClosed { get; set; } = false;
}
