using FluentValidation;
using MediatR;
using MongoDB.Driver.Linq;
using Moq;
using nShop.Catalog.API.Validators;
using nShop.Core.IntegrationEvent;
using nShop.Inventory.Abstractions.Entities;
using nShop.Inventory.API.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace nShop.Inventory.Tests
{
    public class HandlerTests(ServiceFixture serviceFixture) : IClassFixture<ServiceFixture>
    {
        private readonly ServiceFixture serviceFixture = serviceFixture;

        [Fact]
        public async Task Create_Inventory_Notes_Async()
        {
            var inventoryRepository = serviceFixture.Services.GetRequiredService<IInventoryRepository>();
            Assert.NotNull(inventoryRepository);

            var createReceiptNoteHandler = new CreateReceiptNoteHandler(
                new CreateReceiptNoteRequestValidator(),
                inventoryRepository,
                Mock.Of<IMediator>(),
                Mock.Of<IEventBus>()
                );

            var createReceiptNoteRequest = Create_CreateReceiptNoteRequest();

            await createReceiptNoteHandler.Handle(createReceiptNoteRequest, CancellationToken.None);

            var receiptNote = await inventoryRepository.FindReceiptNoteAsync(createReceiptNoteRequest.Id, createReceiptNoteRequest.TenantId);
            Assert.NotNull(receiptNote);

            Assert.Equal(createReceiptNoteRequest.WarehouseId, receiptNote.WarehouseId);
            Assert.Equal(createReceiptNoteRequest.Contract, receiptNote.Contract);
            Assert.Equal(createReceiptNoteRequest.DeliveryPerson, receiptNote.DeliveryPerson);
            Assert.Equal(createReceiptNoteRequest.Id, receiptNote.Id);
            Assert.Equal(createReceiptNoteRequest.Notes, receiptNote.Notes);
            Assert.Equal(createReceiptNoteRequest.CreatedAt, receiptNote.CreatedAt);
            Assert.Equal(createReceiptNoteRequest.CreatedBy, receiptNote.CreatedBy);
            Assert.Equal(createReceiptNoteRequest.ReferenceCode, receiptNote.ReferenceCode);
            Assert.Equal(createReceiptNoteRequest.State, receiptNote.State);
            Assert.Equal(createReceiptNoteRequest.SupplierId, receiptNote.SupplierId);
            foreach (var item in receiptNote.Items)
            {
                var requestItem = createReceiptNoteRequest.Items.FirstOrDefault(i => i.GoodsId == item.GoodsId);
                Assert.NotNull(requestItem);
                Assert.Equal(requestItem.GoodsId, item.GoodsId);
                Assert.Equal(requestItem.GoodsName, item.GoodsName);
                Assert.Equal(requestItem.UnitPrice, item.UnitPrice);
                Assert.Equal(requestItem.Quantity, item.Quantity);
            }

            //var createDeliveryNoteRequest = Create_CreateDeliveryNoteRequest();
            var createDeliveryNoteRequest = new CreateDeliveryNoteRequest()
            {
                Id = Guid.NewGuid(),
                CreatedAt = new DateTime(2025, 01, 31, 23, 59, 59, DateTimeKind.Utc),
                DeliveryDate = new DateTime(2025, 01, 31, 23, 59, 59, DateTimeKind.Utc),
                CreatedBy = Guid.NewGuid(),
                DeliveryPerson = "Test Delivery Person",
                Notes = "Test Notes",
                OrderId = Guid.NewGuid(),
                ReferenceCode = "Test ReferenceCode",
                State = DeliveryNoteStates.Delivered,
                TenantId = createReceiptNoteRequest.TenantId,
                WarehouseId = createReceiptNoteRequest.WarehouseId,
                Items = [
                    new () {
                        Id = Guid.NewGuid(),
                        DeliveryNoteId = Guid.NewGuid(),
                        GoodsId = createReceiptNoteRequest.Items[0].Id,
                        GoodsName = createReceiptNoteRequest.Items[0].GoodsName,
                        Quantity = 5,
                        ReceiptNoteItemId = createReceiptNoteRequest.Items[0].Id,
                        Unit = createReceiptNoteRequest.Items[0].Unit,
                    },
                    new () {
                        Id = Guid.NewGuid(),
                        DeliveryNoteId = Guid.NewGuid(),
                        GoodsId = createReceiptNoteRequest.Items[1].Id,
                        GoodsName = createReceiptNoteRequest.Items[1].GoodsName,
                        Quantity = 5,
                        ReceiptNoteItemId = createReceiptNoteRequest.Items[1].Id,
                        Unit = createReceiptNoteRequest.Items[1].Unit,
                    },
                ]
            };

            var createDeliveryNoteHandler = new CreateDeliveryNoteHandler(
                new CreateDeliveryNoteRequestValidator(),
                inventoryRepository,
                Mock.Of<IMediator>(),
                Mock.Of<IEventBus>()
            );
            await createDeliveryNoteHandler.Handle(createDeliveryNoteRequest, CancellationToken.None);

            receiptNote = await inventoryRepository.FindReceiptNoteAsync(createReceiptNoteRequest.Id, createReceiptNoteRequest.TenantId);

            Assert.NotNull(receiptNote);

            Assert.Equal(createReceiptNoteRequest.Items[0].Quantity - 5, receiptNote.Items[0].QuantityLeft);
            Assert.Equal(createReceiptNoteRequest.Items[1].Quantity - 5, receiptNote.Items[1].QuantityLeft);
            Assert.Equal(createReceiptNoteRequest.Items[2].Quantity, receiptNote.Items[2].QuantityLeft);
            Assert.Equal(createReceiptNoteRequest.Items[3].Quantity, receiptNote.Items[3].QuantityLeft);
            Assert.Equal(createReceiptNoteRequest.Items[4].Quantity, receiptNote.Items[4].QuantityLeft);
        }

        private static CreateReceiptNoteRequest Create_CreateReceiptNoteRequest()
        {
            return new CreateReceiptNoteRequest()
            {
                WarehouseId = Guid.NewGuid(),
                Items =
                [
                    new() {
                        Id = Guid.NewGuid(),
                        GoodsId = Guid.NewGuid(),
                        GoodsName = "Test Goods 1",
                        Quantity = 10,
                        QuantityLeft = 10,
                        Unit = "Test Unit",
                        UnitPrice = 1000
                    },
                    new() {
                        Id = Guid.NewGuid(),
                        GoodsId = Guid.NewGuid(),
                        GoodsName = "Test Goods 2",
                        Quantity = 20,
                        QuantityLeft = 20,
                        Unit = "Test Unit",
                        UnitPrice = 2000
                    },
                    new() {
                        Id = Guid.NewGuid(),
                        GoodsId = Guid.NewGuid(),
                        GoodsName = "Test Goods 3",
                        Quantity = 30,
                        QuantityLeft = 30,
                        Unit = "Test Unit",
                        UnitPrice = 3000
                    },
                    new() {
                        Id = Guid.NewGuid(),
                        GoodsId = Guid.NewGuid(),
                        GoodsName = "Test Goods 4",
                        Quantity = 40,
                        QuantityLeft = 40,
                        Unit = "Test Unit",
                        UnitPrice = 4000
                    },
                    new() {
                        Id = Guid.NewGuid(),
                        GoodsId = Guid.NewGuid(),
                        GoodsName = "Test Goods 5",
                        Quantity = 50,
                        QuantityLeft = 50,
                        Unit = "Test Unit",
                        UnitPrice = 5000
                    },
                ],
                Contract = "Test Contract",
                DeliveryPerson = "Test Delivery Person",
                Id = Guid.NewGuid(),
                Notes = "Test Note",
                CreatedAt = new DateTime(2025, 01, 31, 23, 59, 59, DateTimeKind.Utc),
                CreatedBy = Guid.NewGuid(),
                ReferenceCode = "Test Reference Code",
                State = ReceiptNoteStates.Received,
                SupplierId = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
            };            
        }

        //private static CreateDeliveryNoteRequest Create_CreateDeliveryNoteRequest()
        //{
        //    return new CreateDeliveryNoteRequest()
        //    {
        //        Id = Guid.NewGuid(),
        //        CreatedAt = new DateTime(2025, 01, 31, 23, 59, 59, DateTimeKind.Utc),
        //        DeliveryDate = new DateTime(2025, 01, 31, 23, 59, 59, DateTimeKind.Utc),
        //        CreatedBy = Guid.NewGuid(),
        //        DeliveryPerson = "Test Delivery Person",
        //        Notes = 
        //    };
        //}
    }
}
