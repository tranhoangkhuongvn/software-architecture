using nShop.Inventory.Abstractions.Entities;

namespace nShop.Inventory.Tests
{
    public class InventoryMongoDbRepositoryTests : IClassFixture<SUTWebApplicationFactory<Program>>
    {
        private readonly SUTWebApplicationFactory<Program> app;

        public InventoryMongoDbRepositoryTests(SUTWebApplicationFactory<Program> app)
        {
            this.app = app;
        }

        [Fact]
        public async Task Create_Warehouse_Tests_Async()
        {
            var inventoryRepository = app.Services.GetRequiredService<IInventoryRepository>();
            Assert.NotNull(inventoryRepository);

            var warehouse = new Warehouse()
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                Name = "Warehouse 1",
                Address = new Address()
                {
                    Street = "Street 1",
                    City = "City 1",
                    State = "State 1",
                    Country = "Country 1"
                },
                Description = "Description 1",
                IsClosed = false
            };

            await inventoryRepository.OpenWarehouseAsync(warehouse);

            var foundWarehouse = await inventoryRepository.FindWarehouseAsync(warehouse.Id, warehouse.TenantId);
            Assert.NotNull(foundWarehouse);

            Assert.Equal(warehouse.Id, foundWarehouse!.Id);
            Assert.Equal(warehouse.TenantId, foundWarehouse.TenantId);
            Assert.Equal(warehouse.Name, foundWarehouse.Name);
            Assert.Equal(warehouse.Address.Street, foundWarehouse.Address.Street);
            Assert.Equal(warehouse.Address.City, foundWarehouse.Address.City);
            Assert.Equal(warehouse.Address.State, foundWarehouse.Address.State);
            Assert.Equal(warehouse.Address.Country, foundWarehouse.Address.Country);
            Assert.Equal(warehouse.Description, foundWarehouse.Description);
            Assert.Equal(warehouse.IsClosed, foundWarehouse.IsClosed);

            var area = new WarehouseArea()
            {
                Id = Guid.NewGuid(),
                WarehouseId = warehouse.Id,
                Name = "Area 1",
                Description = "Description 1",
                Code = "Code 1",
                ParentId = null,
                IsActive = true
            };
            await inventoryRepository.OpenWarehouseAreaAsync(area);

            var foundArea = await inventoryRepository.FindWarehouseAreaAsync(area.Id, area.WarehouseId);

            Assert.NotNull(foundArea);
            Assert.Equal(area.Id, foundArea!.Id);
            Assert.Equal(area.WarehouseId, foundArea.WarehouseId);
            Assert.Equal(area.Name, foundArea.Name);
            Assert.Equal(area.Description, foundArea.Description);
            Assert.Equal(area.Code, foundArea.Code);
            Assert.Equal(area.ParentId, foundArea.ParentId);
            Assert.Equal(area.IsActive, foundArea.IsActive);
        }

        [Fact]
        public async Task Create_Notes_Tests_Async()
        {
            var inventoryRepository = app.Services.GetRequiredService<IInventoryRepository>();
            Assert.NotNull(inventoryRepository);
            var warehouse = new Warehouse()
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                Name = "Warehouse 1",
                Address = new Address()
                {
                    Street = "Street 1",
                    City = "City 1",
                    State = "State 1",
                    Country = "Country 1"
                },
                Description = "Description 1",
                IsClosed = false
            };
            await inventoryRepository.OpenWarehouseAsync(warehouse);
            var area = new WarehouseArea()
            {
                Id = Guid.NewGuid(),
                WarehouseId = warehouse.Id,
                Name = "Area 1",
                Description = "Description 1",
                Code = "Code 1",
                ParentId = null,
                IsActive = true
            };
            await inventoryRepository.OpenWarehouseAreaAsync(area);
            var foundArea = await inventoryRepository.FindWarehouseAreaAsync(area.Id, area.WarehouseId);
            Assert.NotNull(foundArea);

            var receiptNote = new ReceiptNote()
            {
                Id = Guid.NewGuid(),
                Contract = "Contract 1",
                DeliveryPerson = "Person 1",
                Notes = "Note 1",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid(),
                ReferenceCode = "Reference 1",
                State = ReceiptNoteStates.Received,
                SupplierId = Guid.NewGuid(),
                TenantId = warehouse.TenantId,
                WarehouseId = warehouse.Id,
                Items =
                [
                    new ReceiptNoteItem()
                    {
                        Id = Guid.NewGuid(),
                        GoodsId = Guid.NewGuid(),
                        GoodsName = "Goods 1",
                        UnitPrice = 100,
                        Quantity = 10,
                        ReceiptNoteId = Guid.NewGuid(),
                        Unit = "Unit 1",
                    },
                    new ReceiptNoteItem()
                    {
                        Id = Guid.NewGuid(),
                        GoodsId = Guid.NewGuid(),
                        GoodsName = "Goods 2",
                        UnitPrice = 200,
                        Quantity = 20,
                        ReceiptNoteId = Guid.NewGuid(),
                        Unit = "Unit 2",
                    },
                    new ReceiptNoteItem()
                    {
                        Id = Guid.NewGuid(),
                        GoodsId = Guid.NewGuid(),
                        GoodsName = "Goods 3",
                        UnitPrice = 300,
                        Quantity = 30,
                        ReceiptNoteId = Guid.NewGuid(),
                        Unit = "Unit 3",
                    }
                ]
            };
            await inventoryRepository.AddReceiptNoteAsync(receiptNote);

            var foundReceiptNote = await inventoryRepository.FindReceiptNoteAsync(receiptNote.Id, receiptNote.TenantId);
            Assert.NotNull(foundReceiptNote);

            Assert.Equal(receiptNote.Id, foundReceiptNote!.Id);
            Assert.Equal(receiptNote.Contract, foundReceiptNote.Contract);
            Assert.Equal(receiptNote.DeliveryPerson, foundReceiptNote.DeliveryPerson);
            Assert.Equal(receiptNote.Notes, foundReceiptNote.Notes);
            //Assert.Equal(receiptNote.ReceiptDate, foundReceiptNote.ReceiptDate);
            Assert.Equal(receiptNote.CreatedBy, foundReceiptNote.CreatedBy);
            Assert.Equal(receiptNote.ReferenceCode, foundReceiptNote.ReferenceCode);
            Assert.Equal(receiptNote.State, foundReceiptNote.State);
            Assert.Equal(receiptNote.SupplierId, foundReceiptNote.SupplierId);
            Assert.Equal(receiptNote.TenantId, foundReceiptNote.TenantId);
            Assert.Equal(receiptNote.WarehouseId, foundReceiptNote.WarehouseId);
            Assert.Equal(receiptNote.Items.Count, foundReceiptNote.Items.Count);

            for (var i = 0; i < receiptNote.Items.Count; i++)
            {
                var item = receiptNote.Items[i];
                var foundItem = foundReceiptNote.Items[i];
                Assert.Equal(item.Id, foundItem.Id);
                Assert.Equal(item.GoodsId, foundItem.GoodsId);
                Assert.Equal(item.GoodsName, foundItem.GoodsName);
                Assert.Equal(item.UnitPrice, foundItem.UnitPrice);
                Assert.Equal(item.Quantity, foundItem.Quantity);
                Assert.Equal(foundReceiptNote.Id, foundItem.ReceiptNoteId);
                Assert.Equal(item.Unit, foundItem.Unit);
            }
        }
    }
}
