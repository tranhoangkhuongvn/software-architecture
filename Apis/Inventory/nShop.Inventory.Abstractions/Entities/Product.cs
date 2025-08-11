namespace nShop.Inventory.Abstractions.Entities;
public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ulong DefaultReorderLevel { get; set; }
}
