namespace nShop.Inventory.Abstractions.Entities
{
    public class WarehouseArea
    {
        public Guid Id { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Code { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}
