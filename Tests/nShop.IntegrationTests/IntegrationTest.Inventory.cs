using Grpc.Net.Client;
using nShop.Inventory.API;
using nShop.Shared;

namespace nShop.IntegrationTests;

public partial class IntegrationTest
{
    [Fact]
    public async Task Inventory_Import_Goods_And_Get_Correct_Quantity()
    {
        using var channel = GrpcChannel.ForAddress(App.GetEndpoint(ServiceConnectionNames.InventoryApi), new GrpcChannelOptions()
        {
            ServiceConfig = new Grpc.Net.Client.Configuration.ServiceConfig { MethodConfigs = { DefaultGrpcOptions.GetMethodConfig() } }
        });
        var inventoryClient = new InventoryService.InventoryServiceClient(channel);

        var tenantId = Guid.NewGuid();
        var openWarehouseRequest = new GrpcOpenWarehouseRequest
        {
            TenantId = tenantId.ToString(),
            Name = "Test Warehouse",
            Code = "test-warehouse",
            Address = new GrpcAddress
            {
                City = "HCMC",
                Country = "Vietnam",
                State = "HCM",
                Street = "123",
                Zipcode = "700000"
            }

        };
        var openWarehouseReply = await inventoryClient.OpenWarehouseAsync(openWarehouseRequest);
        Assert.False(string.IsNullOrEmpty(openWarehouseReply.Id));

        var createReceiptNoteItemRequest = new GrpcCreateReceiptNoteRequest
        {
            TenantId = tenantId.ToString(),
            WarehouseId = openWarehouseReply.Id,
            Contract = Guid.NewGuid().ToString(),
            Notes = "test-notes",
            AreaId = Guid.NewGuid().ToString(),
        };
        var receiptNoteItems = new List<GrpcReceiptNoteItem>
                    {
                        new() {
                            Id = Guid.NewGuid().ToString(),
                            ExpiryDate = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"),
                            GoodsId = Guid.NewGuid().ToString(),
                            Quantity = 10,
                            UnitPrice = 1000,
                            LotNumber = "test-lot-number",
                            Notes = "test-notes",
                            Unit = "test-unit",
                        },
                        new() {
                            Id = Guid.NewGuid().ToString(),
                            ExpiryDate = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"),
                            GoodsId = Guid.NewGuid().ToString(),
                            Quantity = 20,
                            UnitPrice = 2000,
                            LotNumber = "test-lot-number",
                            Notes = "test-notes",
                            Unit = "test-unit",
                        },
                        new() {
                            Id = Guid.NewGuid().ToString(),
                            ExpiryDate = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"),
                            GoodsId = Guid.NewGuid().ToString(),
                            Quantity = 30,
                            UnitPrice = 3000,
                            LotNumber = "test-lot-number",
                            Notes = "test-notes",
                            Unit = "test-unit",
                        }
                    };
        createReceiptNoteItemRequest.Items.AddRange(receiptNoteItems);

        await inventoryClient.CreateReceiptNoteAsync(createReceiptNoteItemRequest);

        var getGoodsRequest = new GrpcGetGoodsQuantityRequest()
        {
            TenantId = tenantId.ToString(),
        };
        getGoodsRequest.GoodsIds.AddRange(receiptNoteItems.Select(x => x.GoodsId));
        var quantityResponse = await inventoryClient.GetGoodsQuantityAsync(getGoodsRequest);

        Assert.Equal(3, quantityResponse.GoodsQuantity.Count);
        foreach (var item in receiptNoteItems)
        {
            Assert.True(quantityResponse.GoodsQuantity.ContainsKey(item.GoodsId));
            Assert.Equal(item.Quantity, quantityResponse.GoodsQuantity[item.GoodsId]);
        }

        var createDeliveryNoteRequest = new GrpcCreateDeliveryNoteRequest
        {
            Id = Guid.NewGuid().ToString(),
            TenantId = tenantId.ToString(),
            WarehouseId = openWarehouseReply.Id,
            Contract = Guid.NewGuid().ToString(),
            Notes = "test-notes",
            AreaId = Guid.NewGuid().ToString(),
            OrderId = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            CreatedBy = Guid.NewGuid().ToString(),
            DeliveryDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            PickupPolicy = ReceiptNoteItemPickupPolicy.PickupPolicyAuto,
            ReferenceCode = Guid.NewGuid().ToString(),
        };

        var deliveryNoteItems = new List<GrpcDeliveryNoteItemRequest>
                    {
                        new() {
                            Id = Guid.NewGuid().ToString(),
                            GoodsId = receiptNoteItems[0].GoodsId,
                            Quantity = 5,
                            Notes = "test-notes",
                            Unit = "test-unit",
                        },
                        new() {
                            Id = Guid.NewGuid().ToString(),
                            GoodsId = receiptNoteItems[1].GoodsId,
                            Quantity = 10,
                            Notes = "test-notes",
                            Unit = "test-unit",
                        },
                        new() {
                            Id = Guid.NewGuid().ToString(),
                            GoodsId = receiptNoteItems[2].GoodsId,
                            Quantity = 15,
                            Notes = "test-notes",
                            Unit = "test-unit",
                        }
                    };
        createDeliveryNoteRequest.Items.AddRange(deliveryNoteItems);

        var createDeliveryNoteResponse = await inventoryClient.CreateDeliveryNoteAsync(createDeliveryNoteRequest);
        Assert.NotNull(createDeliveryNoteResponse);


    }
}
