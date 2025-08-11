using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using nShop.Inventory.Abstractions.Entities;

namespace nShop.Inventory.Repository.MongDb
{
    public class MongoDbInventoryRepository : IInventoryRepository
    {
        private readonly IMongoClient mongoDbClient;
        private readonly MongoDbInventoryRepositoryOptions options;
        private readonly ILogger<MongoDbInventoryRepository> logger;

        private readonly IMongoCollection<Warehouse> warehouseCollection;
        private readonly IMongoCollection<WarehouseArea> warehouseAreaCollection;
        private readonly IMongoCollection<ReceiptNoteBase> receiptNoteCollection;
        private readonly IMongoCollection<MongoDbReceiptNoteItem> receiptNoteItemCollection;
        private readonly IMongoCollection<GoodsQuantityInWarehouse> goodsQuantityInWarehouseCollection;

        public MongoDbInventoryRepository(IMongoClient mongoDbClient, IOptions<MongoDbInventoryRepositoryOptions> options, ILogger<MongoDbInventoryRepository> logger)
        {
            this.mongoDbClient = mongoDbClient;
            this.options = options.Value;
            this.logger = logger;

            var db = mongoDbClient.GetDatabase(this.options.Database);
            warehouseCollection = db.GetCollection<Warehouse>(nameof(Warehouse));
            warehouseAreaCollection = db.GetCollection<WarehouseArea>(nameof(WarehouseArea));
            receiptNoteCollection = db.GetCollection<ReceiptNoteBase>(nameof(ReceiptNote));
            receiptNoteItemCollection = db.GetCollection<MongoDbReceiptNoteItem>(nameof(ReceiptNoteItem));
            goodsQuantityInWarehouseCollection = db.GetCollection<GoodsQuantityInWarehouse>(nameof(GoodsQuantityInWarehouse));
        }

        public async Task<bool> OpenWarehouseAsync(Warehouse warehouse, CancellationToken cancellationToken)
        {
            await warehouseCollection.InsertOneAsync(warehouse, new InsertOneOptions(), cancellationToken);

            return true;
        }
        public async Task<Warehouse?> FindWarehouseAsync(Guid id, Guid tenantId, CancellationToken cancellationToken)
        {
            try
            {
                var ps = await warehouseCollection.FindAsync(p => p.Id == id && p.TenantId == tenantId, cancellationToken: cancellationToken);

                var p = ps.FirstOrDefault(cancellationToken: cancellationToken);
                if (p == null)
                {
                    logger.LogWarning("Warehouse not found by ID: {id}", id);
                }
                else
                {
                    logger.LogDebug("Warehouse found by ID: {id}", id);
                }

                return p;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while finding warehouse by ID: {id}", id);
                throw;
            }
        }

        public async Task OpenWarehouseAreaAsync(WarehouseArea area, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Add Area to Warehouse '{id}'", area.WarehouseId);

                await warehouseAreaCollection.InsertOneAsync(area, new InsertOneOptions(), cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while adding Area");
            }
        }

        public async Task<WarehouseArea> FindWarehouseAreaAsync(Guid id, Guid warehouseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var ps = await warehouseAreaCollection.FindAsync(p => p.Id == id && p.WarehouseId == warehouseId, cancellationToken: cancellationToken);

                var p = ps.FirstOrDefault(cancellationToken: cancellationToken);
                if (p == null)
                {
                    logger.LogWarning("Area not found by ID: {id}", id);
                }
                else
                {
                    logger.LogDebug("Area found by ID: {id}", id);
                }

                return p;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while finding area by ID: {id}", id);
                throw;
            }
        }


        public async Task<WarehouseArea> FindWarehouseAreaAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var ps = await warehouseAreaCollection.FindAsync(p => p.WarehouseId == warehouseId, cancellationToken: cancellationToken);

                var p = ps.FirstOrDefault(cancellationToken: cancellationToken);
                if (p == null)
                {
                    logger.LogWarning("Area not found by WarehouseID: {id}", warehouseId);
                }
                else
                {
                    logger.LogDebug("Area found by WarehouseID: {id}", warehouseId);
                }

                return p;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while finding area by WarehouseID: {id}", warehouseId);
                throw;
            }
        }

        public async Task AddReceiptNoteAsync(ReceiptNote note, CancellationToken cancellationToken = default)
        {
            try
            {
#if MONGODB_TRANSACTION_ENABLE
                // currently .NET Aspire doesn't support MongoDb replSet, which is required for transactions

                using var session = await mongoDbClient.StartSessionAsync(cancellationToken: cancellationToken);
                var transactionOptions = new TransactionOptions(writeConcern: WriteConcern.WMajority);

                await session.WithTransaction(
                async (s, ct) =>
                {
                    var items = note.Items.Select(i => new MongoDbReceiptNoteItem()
                    {
                        Id = i.Id,
                        GoodsId = i.GoodsId,
                        Quantity = i.Quantity,
                        ReceiptNoteId = note.Id,
                        GoodsName = i.GoodsName,
                        Price = i.Price,
                        QuantityLeft = i.QuantityLeft,
                        Unit = i.Unit,
                        WarehouseId = note.WarehouseId,
                        Timestamp = DateTime.UtcNow
                    });

                    await receiptNoteCollection.InsertOneAsync(note, new InsertOneOptions(), cancellationToken);
                    await receiptNoteItemCollection.InsertManyAsync(items, new InsertManyOptions(), cancellationToken);
                },
                transactionOptions,
                cancellationToken);
#else
                var items = note.Items.Select(i => new MongoDbReceiptNoteItem()
                {
                    Id = i.Id,
                    GoodsId = i.GoodsId,
                    Quantity = i.Quantity,
                    ReceiptNoteId = note.Id,
                    GoodsName = i.GoodsName,
                    UnitPrice = i.UnitPrice,
                    QuantityLeft = i.QuantityLeft,
                    Unit = i.Unit,
                    WarehouseId = note.WarehouseId,
                    Timestamp = DateTime.UtcNow
                });

                await receiptNoteCollection.InsertOneAsync(note, new InsertOneOptions(), cancellationToken);
                await receiptNoteItemCollection.InsertManyAsync(items, new InsertManyOptions(), cancellationToken);
#endif
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while adding ReceiptNote");
                throw;
            }
        }

        public async Task<ReceiptNote?> FindReceiptNoteAsync(Guid id, Guid tenantId, CancellationToken cancellationToken = default)
        {
            try
            {
                var ps = await receiptNoteCollection.FindAsync(p => p.Id == id && p.TenantId == tenantId, cancellationToken: cancellationToken);

                var p = ps.FirstOrDefault(cancellationToken: cancellationToken);
                if (p == null)
                {
                    logger.LogWarning("ReceiptNote not found by ID: {id}", id);
                    return null;
                }

                var items = await (await receiptNoteItemCollection.FindAsync(p => p.ReceiptNoteId == id, cancellationToken: cancellationToken)).ToListAsync(cancellationToken: cancellationToken);

                return new ReceiptNote()
                {
                    Id = p.Id,
                    TenantId = p.TenantId,
                    Contract = p.Contract,
                    DeliveryPerson = p.DeliveryPerson,
                    Notes = p.Notes,
                    ReferenceCode = p.ReferenceCode,
                    CreatedAt = p.CreatedAt,
                    CreatedBy = p.CreatedBy,
                    State = p.State,
                    SupplierId = p.SupplierId,
                    WarehouseId = p.WarehouseId,
                    Items = items.Select(i => new ReceiptNoteItem()
                    {
                        Id = i.Id,
                        GoodsId = i.GoodsId,
                        Quantity = i.Quantity,
                        ReceiptNoteId = i.ReceiptNoteId,
                        GoodsName = i.GoodsName,
                        UnitPrice = i.UnitPrice,
                        QuantityLeft = i.QuantityLeft,
                        Unit = i.Unit
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while finding receitp note by ID: {id}", id);
                throw;
            }
        }

        public async Task<FindAvailableReceiptNoteItemsResult> TryFindAvailableReceiptNoteItemsAsync(Guid goodsId, Guid warehouseId, long requiredQuantity, CancellationToken cancellationToken)
        {
            var items = new List<FindAvailableReceiptNoteItem>();

            var collection = receiptNoteItemCollection.Find(p => p.GoodsId == goodsId && p.WarehouseId == warehouseId && p.QuantityLeft > 0).SortBy(p => p.Timestamp).ToEnumerable(cancellationToken: cancellationToken);

#if MONGODB_TRANSACTION_ENABLE
            using var session = await mongoDbClient.StartSessionAsync(cancellationToken: cancellationToken);
            var transactionOptions = new TransactionOptions(writeConcern: WriteConcern.WMajority);

            var transresult = await session.WithTransaction(
            async (s, ct) =>
            {
#endif
            foreach (var item in collection)
                {
                    long q;

                    if (item.QuantityLeft >= requiredQuantity)
                    {
                        q = requiredQuantity;
                        item.QuantityLeft -= requiredQuantity;
                    }
                    else
                    {
                        q = item.QuantityLeft;
                        requiredQuantity -= item.QuantityLeft;
                        item.QuantityLeft = 0;
                    }

                    var update = Builders<MongoDbReceiptNoteItem>.Update
                    .Set(x => x.QuantityLeft, item.QuantityLeft)
                    .Set(x => x.Timestamp, DateTime.UtcNow);

                    var result = await receiptNoteItemCollection.UpdateOneAsync(i => i.Id == item.Id
                        && i.Timestamp == item.Timestamp, // optimistic concurrency control
                    update, cancellationToken: cancellationToken);

                    if (result.ModifiedCount == 0)
                    {
                        throw new Exception("Item has changed before updating");
                    }

                    items.Add(new FindAvailableReceiptNoteItem()
                    {
                        ReceiptNoteId = item.ReceiptNoteId,
                        ReceiptNoteItemId = item.Id,
                        Quantity = q
                    });
                }

                return FindAvailableReceiptNoteItemsResult.Success(items);
#if MONGODB_TRANSACTION_ENABLE
            },
            transactionOptions,
            cancellationToken);

            return transresult;
#endif
        }

        public Task<IEnumerable<GoodsQuantity>> GetGoodsQuantityAsync(IEnumerable<Guid> goodsIds, Guid tenantId, Guid? warehouseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var queryableCollection = goodsQuantityInWarehouseCollection.AsQueryable();
                var q = queryableCollection.Where(g => goodsIds.Contains(g.GoodsId) && g.TenantId == tenantId);
                if (warehouseId != null && warehouseId.Value != Guid.Empty)
                {
                    q = q.Where(g => g.WarehouseId == warehouseId);
                }
                var query = q.GroupBy(g => g.GoodsId).Select(g => new GoodsQuantity()
                {
                    GoodsId = g.Key,
                    Quantity = g.Sum(x => x.Quantity)
                });

                return Task.FromResult<IEnumerable<GoodsQuantity>>([.. query]);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while getting goods quantity");
                throw;
            }
        }

        public async Task AddGoodsQuantityAsync(Guid goodsId, long quantity, Guid warehouseId, Guid tenantId, CancellationToken cancellationToken)
        {
            var filter = Builders<GoodsQuantityInWarehouse>.Filter.Eq(r => r.GoodsId, goodsId) 
                & Builders<GoodsQuantityInWarehouse>.Filter.Eq(r => r.WarehouseId, warehouseId)
                & Builders<GoodsQuantityInWarehouse>.Filter.Eq(r => r.TenantId, tenantId)
                ;
            var update = Builders<GoodsQuantityInWarehouse>.Update.Inc(r => r.Quantity, quantity);

            var result = await goodsQuantityInWarehouseCollection.UpdateOneAsync(filter, update, new UpdateOptions() 
            {
            }, cancellationToken);

            if (result.ModifiedCount == 0)
            {
                await goodsQuantityInWarehouseCollection.InsertOneAsync(new GoodsQuantityInWarehouse()
                {
                    GoodsId = goodsId,
                    Quantity = quantity,
                    WarehouseId = warehouseId,
                    TenantId = tenantId
                }, new InsertOneOptions(), cancellationToken);
            }
        }

        public async Task<TryCreateDeliveryNoteResult> TryCreateDeliveryNoteItemsAsync(Guid warehouseId, IEnumerable<DeliveryNoteItem> items, CancellationToken cancellationToken)
        {
            var list = new List<TryCreateDeliveryNoteItemsResult>();

#if MONGODB_TRANSACTION_ENABLE
            using var session = await mongoDbClient.StartSessionAsync(cancellationToken: cancellationToken);
            var transactionOptions = new TransactionOptions(writeConcern: WriteConcern.WMajority);

            var transresult = await session.WithTransaction(
            async (s, ct) =>
            {
#endif
            foreach (var deliveryNoteRequestItem in items)
            {
                var collection = receiptNoteItemCollection.Find(p => p.GoodsId == deliveryNoteRequestItem.GoodsId && p.WarehouseId == warehouseId && p.QuantityLeft > 0).SortBy(p => p.Timestamp).ToEnumerable(cancellationToken: cancellationToken);
                var requiredQuantity = deliveryNoteRequestItem.Quantity;

                foreach (var item in collection)
                {
                    long q;

                    if (item.QuantityLeft >= requiredQuantity)
                    {
                        q = requiredQuantity;
                        item.QuantityLeft -= requiredQuantity;
                    }
                    else
                    {
                        q = item.QuantityLeft;
                        requiredQuantity -= item.QuantityLeft;
                        item.QuantityLeft = 0;
                    }

                    var update = Builders<MongoDbReceiptNoteItem>.Update
                    .Set(x => x.QuantityLeft, item.QuantityLeft)
                    .Set(x => x.Timestamp, DateTime.UtcNow);

                    var result = await receiptNoteItemCollection.UpdateOneAsync(i => i.Id == item.Id
                        && i.Timestamp == item.Timestamp, // optimistic concurrency control
                    update, cancellationToken: cancellationToken);

                    if (result.ModifiedCount == 0)
                    {
                        throw new Exception("Item has changed before updating");
                    }

                    list.Add(new TryCreateDeliveryNoteItemsResult()
                    {
                        ReceiptNoteId = item.ReceiptNoteId,
                        ReceiptNoteItemId = item.Id,
                        Quantity = q
                    });
                }

                if (requiredQuantity > 0)
                {
                    throw new Exception("Not enough goods in stock");
                }
            }
#if MONGODB_TRANSACTION_ENABLE
            },
            transactionOptions,
            cancellationToken);
#endif

            return TryCreateDeliveryNoteResult.Success(list);
        }


        private class MongoDbReceiptNoteItem : ReceiptNoteItem
        {
            public Guid WarehouseId { get; set; }

            public DateTime Timestamp { get; set; }
        }
    }
}
